namespace InsurerPortal.Application.Models.Claims;

public sealed record PreAuthProfile(
    string LoginType,
    string CompanyCode,
    string Bodo,
    string RegionalOfficeCode,
    string DivisionalOfficeCode,
    string BranchOfficeCode,
    string Brid,
    string PlanId,
    string Sector);
