namespace InsurerPortal.Application.Models.Auth;

public sealed record MpPowerLoginCommand(string UserName, string Password, string CompanyCode);
