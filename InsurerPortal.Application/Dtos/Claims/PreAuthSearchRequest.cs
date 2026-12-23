namespace InsurerPortal.Application.Dtos.Claims;

public sealed record PreAuthSearchRequest(
    DateOnly FromDate,
    DateOnly ToDate,
    string RegionalOfficeCode,
    string BranchOfficeCode);
