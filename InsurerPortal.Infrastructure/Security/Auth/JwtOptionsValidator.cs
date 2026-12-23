using Microsoft.Extensions.Options;

namespace InsurerPortal.Infrastructure.Security.Auth;

public sealed class JwtOptionsValidator : IValidateOptions<JwtOptions>
{
    private const int MinSigningKeyLength = 32;
    private const int MaxExpiryMinutes = 1440;

    public ValidateOptionsResult Validate(string? name, JwtOptions options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.Issuer)) failures.Add("Jwt:Issuer is required.");
        if (string.IsNullOrWhiteSpace(options.Audience)) failures.Add("Jwt:Audience is required.");
        if (options.SigningKey.Length < MinSigningKeyLength)
            failures.Add($"Jwt:SigningKey must be at least {MinSigningKeyLength} characters.");
        if (options.ExpiryMinutes is < 1 or > MaxExpiryMinutes)
            failures.Add($"Jwt:ExpiryMinutes must be between 1 and {MaxExpiryMinutes}.");

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
