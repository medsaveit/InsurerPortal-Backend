namespace InsurerPortal.Application.Models.Auth;

public sealed record LicHoLoginResult(AuthenticatedUser User, AccessToken Token);
