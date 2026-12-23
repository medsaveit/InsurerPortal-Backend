namespace InsurerPortal.Application.Models.Auth;

public sealed record PortalUserRecord(
    string LoginId,
    string Group,
    string InsuranceCompany,
    string Level,
    string Branch,
    bool IsAuthorised,
    bool PasswordChangeRequired,
    string MobileNo = "");
