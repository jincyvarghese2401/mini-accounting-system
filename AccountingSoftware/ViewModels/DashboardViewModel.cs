using AccountingSoftware.Models;

namespace AccountingSoftware.ViewModels;

public class DashboardViewModel
{
    public int AccountCount { get; set; }
    public int EntryCount { get; set; }

    public decimal TotalAssets { get; set; }
    public decimal TotalLiabilities { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit => TotalIncome - TotalExpenses;

    public List<JournalSummary> RecentEntries { get; set; } = new();
}
