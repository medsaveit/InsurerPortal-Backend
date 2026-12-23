namespace InsurerPortal.Domain.Users;

public static class MobileNumber
{
    private static readonly char[] AllowedFirstDigits = ['6', '7', '8', '9'];

    public static bool TryNormalize(string? raw, out string normalized)
    {
        normalized = string.Empty;

        foreach (var part in (raw ?? string.Empty).Split(','))
        {
            var candidate = part.Trim();
            if (candidate.StartsWith('0'))
            {
                candidate = candidate[1..];
            }

            if (candidate.Length == 10
                && candidate.All(char.IsAsciiDigit)
                && AllowedFirstDigits.Contains(candidate[0]))
            {
                normalized = candidate;
                return true;
            }
        }

        return false;
    }

    public static string Mask(string mobile) => "****" + mobile[^3..];
}
