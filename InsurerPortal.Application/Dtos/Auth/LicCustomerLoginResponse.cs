using InsurerPortal.Application.Models.Auth;
namespace InsurerPortal.Application.Dtos.Auth;

public sealed record LicCustomerLoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string PolicyNumber,
    string CoveredPersonName,
    string Portal);
