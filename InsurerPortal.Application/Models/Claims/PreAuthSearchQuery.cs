namespace InsurerPortal.Application.Models.Claims;

public sealed record PreAuthSearchQuery(
    DateOnly FromDate,
    DateOnly ToDate,
    string RegionalOfficeCode,
    string BranchOfficeCode);
