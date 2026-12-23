using System.Globalization;

namespace InsurerPortal.Infrastructure.Repositories.ClaimMis;

/// <summary>
/// Flag='4'/'5'/'10' branches of usp_InsurerClaimStatus alias columns with spaces/dots
/// (e.g. "[File No]", "[UTR NO.]"), which Dapper cannot bind to C# property names by convention.
/// Rows are therefore queried as dynamic (Dapper's IDictionary-backed DapperRow) and looked up here
/// by their exact legacy column name.
/// </summary>
internal static class ClaimMisValue
{
    public static IReadOnlyDictionary<string, object?> ToLookup(object row)
    {
        var dict = (IDictionary<string, object>)row;
        return dict.ToDictionary(kv => kv.Key, kv => (object?)kv.Value, StringComparer.OrdinalIgnoreCase);
    }

    public static string Text(IReadOnlyDictionary<string, object?> row, string column) =>
        row.TryGetValue(column, out var value) ? Convert.ToString(value)?.Trim() ?? string.Empty : string.Empty;

    public static int Int(IReadOnlyDictionary<string, object?> row, string column)
    {
        if (!row.TryGetValue(column, out var value) || value is null or DBNull)
        {
            return 0;
        }

        try
        {
            return Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is InvalidCastException or FormatException or OverflowException)
        {
            return 0;
        }
    }

    /// <summary>Matches the legacy grid's CONVERT(..., 103) formatting (dd/MM/yyyy) for SP-formatted or raw date values.</summary>
    public static string Date(IReadOnlyDictionary<string, object?> row, string column)
    {
        if (!row.TryGetValue(column, out var value) || value is null or DBNull)
        {
            return string.Empty;
        }

        if (value is DateTime dateTime)
        {
            return dateTime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        var text = Convert.ToString(value)?.Trim() ?? string.Empty;
        return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
            : text;
    }

    public static string Decimal(IReadOnlyDictionary<string, object?> row, string column)
    {
        if (!row.TryGetValue(column, out var value) || value is null or DBNull)
        {
            return string.Empty;
        }

        try
        {
            return Convert.ToDecimal(value, CultureInfo.InvariantCulture).ToString("0.00", CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is InvalidCastException or FormatException or OverflowException)
        {
            return Text(row, column);
        }
    }
}
