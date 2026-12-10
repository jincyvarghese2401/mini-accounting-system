namespace AccountingSoftware.Models;

/// <summary>
/// One journal entry (voucher). It has many lines, each line is either a debit or a credit.
/// The same class is used to show an entry and to receive it from the entry form.
/// </summary>
public class JournalEntry
{
    /// <summary>JV, PV or RV</summary>
    public string Type { get; set; } = "JV";

    /// <summary>Empty for a new entry. The reference is generated when saving.</summary>
    public string? Reference { get; set; }

    public DateTime Date { get; set; } = DateTime.Today;

    public List<JournalLine> Lines { get; set; } = new();

    public decimal TotalDebit => Lines.Sum(l => l.Debit);
    public decimal TotalCredit => Lines.Sum(l => l.Credit);
}

public class JournalLine
{
    public string AccountCode { get; set; } = "";

    /// <summary>Only filled when reading an entry from the database</summary>
    public string? AccountName { get; set; }

    public string? Narration { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
}

/// <summary>One row of the journal list page.</summary>
public class JournalSummary
{
    public string Reference { get; set; } = "";
    public string Type { get; set; } = "";
    public DateTime Date { get; set; }
    public string? Narration { get; set; }
    public decimal Amount { get; set; }
}

public static class EntryTypes
{
    public static readonly Dictionary<string, string> All = new()
    {
        { "JV", "Journal Voucher" },
        { "PV", "Payment Voucher" },
        { "RV", "Receipt Voucher" }
    };

    public static string GetName(string type)
    {
        return All.TryGetValue(type, out var name) ? name : type;
    }
}
