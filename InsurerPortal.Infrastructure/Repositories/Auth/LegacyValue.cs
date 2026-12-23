namespace InsurerPortal.Infrastructure.Repositories.Auth;

internal static class LegacyValue
{
    public static string Text(object? value) =>
        Convert.ToString(value)?.Trim().ToUpperInvariant() ?? string.Empty;

    public static bool Flag(object? value)
    {
        if (value is null or DBNull)
        {
            return false;
        }

        try
        {
            return Convert.ToBoolean(value);
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException)
        {
            return false;
        }
    }
}
