using AccountingSoftware.DAL;
using AccountingSoftware.Models;
using AccountingSoftware.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AccountingSoftware.Controllers;

public class AccountsController : Controller
{
    private readonly AccountDAL _accountDal;

    public AccountsController(AccountDAL accountDal)
    {
        _accountDal = accountDal;
    }

    public IActionResult Index()
    {
        return View(_accountDal.GetAll());
    }

    public IActionResult Create()
    {
        return View("Form", BuildForm(new Account()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AccountFormViewModel form)
    {
        string code = (form.Account.AccountCode ?? "").Trim();

        if (code != "" && _accountDal.CodeExists(code, 0))
        {
            ModelState.AddModelError("Account.AccountCode", "This account code is already used");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", BuildForm(form.Account));
        }

        _accountDal.Create(form.Account);
        TempData["Success"] = "Account created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var account = _accountDal.GetById(id);
        if (account == null)
        {
            return NotFound();
        }
        return View("Form", BuildForm(account));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(AccountFormViewModel form)
    {
        var account = form.Account;
        var existing = _accountDal.GetById(account.Id);
        if (existing == null)
        {
            return NotFound();
        }

        string newCode = (account.AccountCode ?? "").Trim();

        if (newCode != "" && _accountDal.CodeExists(newCode, account.Id))
        {
            ModelState.AddModelError("Account.AccountCode", "This account code is already used");
        }
        // Journal lines point to the account code, so it cannot change once the account is used
        else if (newCode != "" && newCode != existing.AccountCode && _accountDal.HasTransactions(existing.AccountCode))
        {
            ModelState.AddModelError("Account.AccountCode", "The code cannot be changed because this account has journal entries");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", BuildForm(account));
        }

        _accountDal.Update(account);
        TempData["Success"] = "Account updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var account = _accountDal.GetById(id);
        if (account == null)
        {
            return NotFound();
        }

        if (_accountDal.HasTransactions(account.AccountCode))
        {
            TempData["Error"] = $"'{account.AccountName}' cannot be deleted because it has journal entries.";
            return RedirectToAction(nameof(Index));
        }

        _accountDal.Delete(id);
        TempData["Success"] = "Account deleted.";
        return RedirectToAction(nameof(Index));
    }

    // Fills the drop-down lists of the form
    private AccountFormViewModel BuildForm(Account account)
    {
        return new AccountFormViewModel
        {
            Account = account,
            Countries = _accountDal.GetCountries()
                .Select(c => new SelectListItem(c.Name, c.Code))
                .ToList(),
            AccountTypes = AccountTypes.All
                .Select(t => new SelectListItem(t, t))
                .ToList()
        };
    }
}
