namespace AccountingSoftware.Models;

/// <summary>The five basic account types used in accounting.</summary>
public static class AccountTypes
{
    public const string Asset = "Asset";
    public const string Liability = "Liability";
    public const string Equity = "Equity";
    public const string Income = "Income";
    public const string Expense = "Expense";

    public static readonly string[] All = { Asset, Liability, Equity, Income, Expense };
}
