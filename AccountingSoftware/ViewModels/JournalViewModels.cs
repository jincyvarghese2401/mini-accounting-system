using AccountingSoftware.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AccountingSoftware.ViewModels;

public class JournalListViewModel
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? Type { get; set; }
    public List<JournalSummary> Entries { get; set; } = new();
}

public class JournalFormViewModel
{
    public JournalEntry Entry { get; set; } = new();
    public List<SelectListItem> Accounts { get; set; } = new();
    public bool IsEdit { get; set; }
}
