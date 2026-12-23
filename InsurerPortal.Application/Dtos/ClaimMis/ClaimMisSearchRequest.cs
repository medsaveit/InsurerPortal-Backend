namespace InsurerPortal.Application.Dtos.ClaimMis;

/// <summary>PolicyNo is required only when ReportType is "P" (Claims Dump By Policy No).</summary>
public sealed record ClaimMisSearchRequest(
    string ReportType,
    string ClaimType,
    DateOnly FromDate,
    DateOnly ToDate,
    string RegionalOfficeCode,
    string BranchOfficeCode,
    string PolicyNo);
