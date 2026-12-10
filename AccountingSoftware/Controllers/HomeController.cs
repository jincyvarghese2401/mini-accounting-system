using System.Diagnostics;
using AccountingSoftware.DAL;
using AccountingSoftware.Models;
using AccountingSoftware.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AccountingSoftware.Controllers;

public class HomeController : Controller
{
    private readonly AccountDAL _accountDal;
    private readonly JournalDAL _journalDal;
    private readonly ReportDAL _reportDal;

    public HomeController(AccountDAL accountDal, JournalDAL journalDal, ReportDAL reportDal)
    {
        _accountDal = accountDal;
        _journalDal = journalDal;
        _reportDal = reportDal;
    }

    public IActionResult Index()
    {
        var totals = _reportDal.GetAccountTotals(null, null);
        var entries = _journalDal.GetEntries(null, null, null);

        var model = new DashboardViewModel
        {
            AccountCount = totals.Count,
            EntryCount = entries.Count,
            RecentEntries = entries.Take(5).ToList(),

            // Assets and expenses grow with debits, the others grow with credits
            TotalAssets = totals.Where(t => t.Type == AccountTypes.Asset).Sum(t => t.Net),
            TotalLiabilities = totals.Where(t => t.Type == AccountTypes.Liability).Sum(t => -t.Net),
            TotalIncome = totals.Where(t => t.Type == AccountTypes.Income).Sum(t => -t.Net),
            TotalExpenses = totals.Where(t => t.Type == AccountTypes.Expense).Sum(t => t.Net)
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
