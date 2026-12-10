using AccountingSoftware.DAL;
using AccountingSoftware.Models;
using AccountingSoftware.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AccountingSoftware.Controllers;

public class ReportsController : Controller
{
    private readonly ReportDAL _reportDal;
    private readonly AccountDAL _accountDal;

    public ReportsController(ReportDAL reportDal, AccountDAL accountDal)
    {
        _reportDal = reportDal;
        _accountDal = accountDal;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult TrialBalance(DateTime? from, DateTime? to)
    {
        var rows = _reportDal.GetAccountTotals(from, to)
            .Where(r => r.Debit != 0 || r.Credit != 0)   // hide accounts with no activity
            .ToList();

        return View(new TrialBalanceViewModel { From = from, To = to, Rows = rows });
    }

    public IActionResult Ledger(string? accountCode, DateTime? from, DateTime? to)
    {
        var accounts = _accountDal.GetAll();

        var model = new LedgerViewModel
        {
            AccountCode = accountCode,
            From = from,
            To = to,
            Accounts = accounts
                .Select(a => new SelectListItem($"{a.AccountCode} - {a.AccountName}", a.AccountCode))
                .ToList()
        };

        var account = accounts.FirstOrDefault(a => a.AccountCode == accountCode);
        if (account == null)
        {
            return View(model);   // no account selected yet, only show the filter
        }

        model.AccountName = account.AccountName;
        model.OpeningBalance = from.HasValue ? _reportDal.GetBalanceBefore(account.AccountCode, from.Value) : 0;
        model.Lines = _reportDal.GetLedgerLines(account.AccountCode, from, to);

        // Running balance after each line
        decimal balance = model.OpeningBalance;
        foreach (var line in model.Lines)
        {
            balance += line.Debit - line.Credit;
            line.Balance = balance;
        }

        return View(model);
    }

    public IActionResult ProfitAndLoss(DateTime? from, DateTime? to)
    {
        var totals = _reportDal.GetAccountTotals(from, to);

        var model = new ProfitLossViewModel
        {
            From = from,
            To = to,
            // Income grows with credits, expenses grow with debits
            Income = ToLines(totals, AccountTypes.Income, isDebitNature: false),
            Expenses = ToLines(totals, AccountTypes.Expense, isDebitNature: true)
        };
        return View(model);
    }

    public IActionResult BalanceSheet(DateTime? asOf)
    {
        var totals = _reportDal.GetAccountTotals(null, asOf);

        decimal income = totals.Where(t => t.Type == AccountTypes.Income).Sum(t => -t.Net);
        decimal expenses = totals.Where(t => t.Type == AccountTypes.Expense).Sum(t => t.Net);

        var model = new BalanceSheetViewModel
        {
            AsOf = asOf,
            Assets = ToLines(totals, AccountTypes.Asset, isDebitNature: true),
            Liabilities = ToLines(totals, AccountTypes.Liability, isDebitNature: false),
            Equity = ToLines(totals, AccountTypes.Equity, isDebitNature: false),
            NetProfit = income - expenses
        };
        return View(model);
    }

    // Picks the accounts of one type and calculates their balance, hiding zero balances
    private static List<ReportLine> ToLines(List<TrialBalanceRow> totals, string type, bool isDebitNature)
    {
        return totals
            .Where(t => t.Type == type)
            .Select(t => new ReportLine
            {
                Code = t.Code,
                Name = t.Name,
                Amount = isDebitNature ? t.Net : -t.Net
            })
            .Where(l => l.Amount != 0)
            .ToList();
    }
}
