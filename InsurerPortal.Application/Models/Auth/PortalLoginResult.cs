namespace InsurerPortal.Application.Models.Auth;

public sealed record PortalLoginResult(AuthenticatedUser User, AccessToken Token, bool PasswordChangeRequired);
