using InsurerPortal.Application.Models.Auth;
namespace InsurerPortal.Application.Dtos.Auth;

public sealed record PortalLoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string UserName,
    string Portal,
    string Group,
    bool PasswordChangeRequired);
