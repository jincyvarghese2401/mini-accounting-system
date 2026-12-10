using AccountingSoftware.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AccountingSoftware.ViewModels;

public class TrialBalanceViewModel
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public List<TrialBalanceRow> Rows { get; set; } = new();

    // The trial balance shows each account's closing balance on the debit or credit side
    public decimal TotalDebit => Rows.Where(r => r.Net > 0).Sum(r => r.Net);
    public decimal TotalCredit => Rows.Where(r => r.Net < 0).Sum(r => -r.Net);
}

public class LedgerViewModel
{
    public string? AccountCode { get; set; }
    public string? AccountName { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public List<SelectListItem> Accounts { get; set; } = new();

    public decimal OpeningBalance { get; set; }
    public List<LedgerLine> Lines { get; set; } = new();

    public decimal TotalDebit => Lines.Sum(l => l.Debit);
    public decimal TotalCredit => Lines.Sum(l => l.Credit);
    public decimal ClosingBalance => OpeningBalance + TotalDebit - TotalCredit;
}

public class ProfitLossViewModel
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }

    public List<ReportLine> Income { get; set; } = new();
    public List<ReportLine> Expenses { get; set; } = new();

    public decimal TotalIncome => Income.Sum(i => i.Amount);
    public decimal TotalExpenses => Expenses.Sum(e => e.Amount);
    public decimal NetProfit => TotalIncome - TotalExpenses;
}

public class BalanceSheetViewModel
{
    public DateTime? AsOf { get; set; }

    public List<ReportLine> Assets { get; set; } = new();
    public List<ReportLine> Liabilities { get; set; } = new();
    public List<ReportLine> Equity { get; set; } = new();

    /// <summary>Profit up to the date. It is added to equity so the sheet balances.</summary>
    public decimal NetProfit { get; set; }

    public decimal TotalAssets => Assets.Sum(a => a.Amount);
    public decimal TotalLiabilities => Liabilities.Sum(l => l.Amount);
    public decimal TotalEquity => Equity.Sum(e => e.Amount) + NetProfit;
}
