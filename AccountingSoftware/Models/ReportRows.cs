namespace AccountingSoftware.Models;

/// <summary>Total debit and credit of one account (used by all reports).</summary>
public class TrialBalanceRow
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }

    /// <summary>Debit minus credit. Positive means the account has a debit balance.</summary>
    public decimal Net => Debit - Credit;
}

/// <summary>One transaction line of an account ledger.</summary>
public class LedgerLine
{
    public DateTime Date { get; set; }
    public string Reference { get; set; } = "";
    public string? Narration { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }

    /// <summary>Running balance (debit minus credit), calculated in the controller.</summary>
    public decimal Balance { get; set; }
}

/// <summary>A name and an amount, used in Profit &amp; Loss and Balance Sheet.</summary>
public class ReportLine
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Amount { get; set; }
}
