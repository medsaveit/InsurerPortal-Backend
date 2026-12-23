namespace InsurerPortal.Application.Models.Auth;

public sealed record AuthenticatedUser(
    string UserName,
    string Portal,
    string BodoCode,
    string GroupLogin,
    string Level = "",
    string InsuranceCompany = "",
    string Branch = "",
    string PolicyNumber = "");
