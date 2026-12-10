using System.Globalization;

namespace AccountingSoftware.Helpers;

/// <summary>Small helpers so numbers and dates look the same on every page.</summary>
public static class Format
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public static string Amount(decimal value)
    {
        return value.ToString("N2", Culture);
    }

    /// <summary>Shows a balance with Dr (debit) or Cr (credit) after it.</summary>
    public static string Balance(decimal value)
    {
        if (value == 0)
        {
            return "0.00";
        }
        return Math.Abs(value).ToString("N2", Culture) + (value > 0 ? " Dr" : " Cr");
    }

    public static string Date(DateTime date)
    {
        return date.ToString("dd MMM yyyy", Culture);
    }

    /// <summary>Value for an HTML date input (yyyy-MM-dd). Empty when there is no date.</summary>
    public static string DateInput(DateTime? date)
    {
        return date.HasValue ? date.Value.ToString("yyyy-MM-dd", Culture) : "";
    }
}
