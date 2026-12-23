using InsurerPortal.Application.Models.Auth;
namespace InsurerPortal.Application.Dtos.Auth;

public sealed record LicHoLoginResponse(string AccessToken, DateTime ExpiresAtUtc, string UserName, string Portal);
