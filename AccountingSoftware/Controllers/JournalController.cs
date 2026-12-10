using AccountingSoftware.DAL;
using AccountingSoftware.Models;
using AccountingSoftware.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AccountingSoftware.Controllers;

public class JournalController : Controller
{
    private readonly JournalDAL _journalDal;
    private readonly AccountDAL _accountDal;
    private readonly ILogger<JournalController> _logger;

    public JournalController(JournalDAL journalDal, AccountDAL accountDal, ILogger<JournalController> logger)
    {
        _journalDal = journalDal;
        _accountDal = accountDal;
        _logger = logger;
    }

    public IActionResult Index(DateTime? from, DateTime? to, string? type)
    {
        var model = new JournalListViewModel
        {
            From = from,
            To = to,
            Type = type,
            Entries = _journalDal.GetEntries(from, to, type)
        };
        return View(model);
    }

    public IActionResult Details(string reference)
    {
        var entry = _journalDal.GetByReference(reference);
        if (entry == null)
        {
            return NotFound();
        }
        return View(entry);
    }

    public IActionResult Create()
    {
        var entry = new JournalEntry();
        // Start with two empty lines (one debit, one credit)
        entry.Lines.Add(new JournalLine());
        entry.Lines.Add(new JournalLine());

        return View("Form", BuildForm(entry, isEdit: false));
    }

    public IActionResult Edit(string reference)
    {
        var entry = _journalDal.GetByReference(reference);
        if (entry == null)
        {
            return NotFound();
        }
        return View("Form", BuildForm(entry, isEdit: true));
    }

    /// <summary>
    /// Called by journal.js (AJAX) for both new and edited entries.
    /// A new entry has no reference, an edited entry already has one.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save([FromBody] JournalEntry entry)
    {
        if (entry == null)
        {
            return Json(new { success = false, message = "The data could not be read. Please check the date and amounts and try again." });
        }

        bool isEdit = !string.IsNullOrWhiteSpace(entry.Reference);

        string? error = ValidateEntry(entry, isEdit);
        if (error != null)
        {
            return Json(new { success = false, message = error });
        }

        try
        {
            string reference = _journalDal.Save(entry, isEdit);
            TempData["Success"] = $"Journal entry {reference} saved successfully.";
            return Json(new { success = true, redirectUrl = Url.Action(nameof(Details), new { reference }) });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not save journal entry");
            return Json(new { success = false, message = "The entry could not be saved. Please check the database connection and try again." });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string reference)
    {
        if (_journalDal.GetByReference(reference) == null)
        {
            return NotFound();
        }

        _journalDal.Delete(reference);
        TempData["Success"] = $"Journal entry {reference} deleted.";
        return RedirectToAction(nameof(Index));
    }

    // Returns an error message, or null when the entry is valid
    private string? ValidateEntry(JournalEntry entry, bool isEdit)
    {
        if (!EntryTypes.All.ContainsKey(entry.Type ?? ""))
        {
            return "Please select a voucher type.";
        }
        if (entry.Date.Year < 2000)
        {
            return "Please select a valid date.";
        }

        if (isEdit)
        {
            var existing = _journalDal.GetByReference(entry.Reference!);
            if (existing == null)
            {
                return "This entry no longer exists.";
            }
            if (existing.Type != entry.Type)
            {
                return "The voucher type of an existing entry cannot be changed.";
            }
        }

        if (entry.Lines == null || entry.Lines.Count < 2)
        {
            return "A journal entry needs at least two lines.";
        }

        var accountCodes = _accountDal.GetAll().Select(a => a.AccountCode).ToHashSet();

        for (int i = 0; i < entry.Lines.Count; i++)
        {
            var line = entry.Lines[i];
            int number = i + 1;

            if (string.IsNullOrWhiteSpace(line.AccountCode) || !accountCodes.Contains(line.AccountCode))
            {
                return $"Line {number}: please select an account.";
            }
            if (line.Debit < 0 || line.Credit < 0)
            {
                return $"Line {number}: amounts cannot be negative.";
            }
            if (line.Debit > 0 && line.Credit > 0)
            {
                return $"Line {number}: enter either a debit or a credit, not both.";
            }
            if (line.Debit == 0 && line.Credit == 0)
            {
                return $"Line {number}: please enter an amount.";
            }
            if (Math.Round(line.Debit, 2) != line.Debit || Math.Round(line.Credit, 2) != line.Credit)
            {
                return $"Line {number}: use at most two decimal places.";
            }
            if (line.Debit > 1_000_000_000_000m || line.Credit > 1_000_000_000_000m)
            {
                return $"Line {number}: the amount is too large.";
            }
            if (line.Narration != null && line.Narration.Length > 255)
            {
                return $"Line {number}: the narration is too long (maximum 255 characters).";
            }
        }

        // The basic rule of double entry accounting
        if (entry.TotalDebit != entry.TotalCredit)
        {
            return $"Total debit ({entry.TotalDebit:N2}) and total credit ({entry.TotalCredit:N2}) must be equal.";
        }

        return null;
    }

    private JournalFormViewModel BuildForm(JournalEntry entry, bool isEdit)
    {
        return new JournalFormViewModel
        {
            Entry = entry,
            IsEdit = isEdit,
            Accounts = _accountDal.GetAll()
                .Select(a => new SelectListItem($"{a.AccountCode} - {a.AccountName}", a.AccountCode))
                .ToList()
        };
    }
}
