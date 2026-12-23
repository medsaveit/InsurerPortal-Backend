namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>
/// PolicyNo is required only when ReportType is <see cref="ClaimMisReportType.PolicyDump"/>;
/// ClaimType is ignored in that case (legacy SP Flag='10' does not use @SearchType).
/// </summary>
public sealed record ClaimMisSearchQuery(
    string ReportType,
    string ClaimType,
    DateOnly FromDate,
    DateOnly ToDate,
    string RegionalOfficeCode,
    string BranchOfficeCode,
    string PolicyNo);
