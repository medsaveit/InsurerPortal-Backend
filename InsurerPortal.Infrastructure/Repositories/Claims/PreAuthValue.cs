using System.Globalization;

namespace InsurerPortal.Infrastructure.Repositories.Claims;

internal static class PreAuthValue
{
    public static string Text(object? value) =>
        Convert.ToString(value)?.Trim() ?? string.Empty;

    public static string Code(object? value) =>
        Text(value).ToUpperInvariant();

    /// <summary>
    /// The SP's Flag='8' query selects MIMSCLINT1005.fcdt twice (a formatted varchar and the raw datetime),
    /// both aliased "fcdt". Whichever one Dapper binds, the underlying date is the same column's value, so
    /// this formats either representation the same way the legacy grid displayed it (CONVERT(..., 103): dd/MM/yyyy).
    /// </summary>
    public static string Date(object? value)
    {
        switch (value)
        {
            case null or DBNull:
                return string.Empty;
            case DateTime dateTime:
                return dateTime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            default:
                var text = Text(value);
                return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
                    ? parsed.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                    : text;
        }
    }

    public static string Decimal(object? value)
    {
        if (value is null or DBNull)
        {
            return string.Empty;
        }

        try
        {
            return Convert.ToDecimal(value, CultureInfo.InvariantCulture).ToString("0.00", CultureInfo.InvariantCulture);
        }
        catch (InvalidCastException)
        {
            return Text(value);
        }
    }

    public static bool Boolean(object? value)
    {
        if (value is null or DBNull)
        {
            return false;
        }

        return value switch
        {
            bool b => b,
            byte b => b != 0,
            int i => i != 0,
            string s => s.Equals("true", StringComparison.OrdinalIgnoreCase)
                     || s.Equals("1", StringComparison.OrdinalIgnoreCase)
                     || s.Equals("yes", StringComparison.OrdinalIgnoreCase),
            _ => false,
        };
    }
}
