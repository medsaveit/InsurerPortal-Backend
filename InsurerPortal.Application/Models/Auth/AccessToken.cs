namespace InsurerPortal.Application.Models.Auth;

public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);
