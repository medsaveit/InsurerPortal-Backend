namespace InsurerPortal.Application.Dtos.Auth;

public sealed record MpPowerLoginRequest(string UserName, string Password, string CompanyCode);
