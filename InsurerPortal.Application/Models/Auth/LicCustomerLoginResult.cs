namespace InsurerPortal.Application.Models.Auth;

public sealed record LicCustomerLoginResult(AuthenticatedUser User, AccessToken Token, string CoveredPersonName);
