namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>
/// Maps to legacy rdoMisType values (the SP's @SearchType parameter).
/// Ignored when ReportType is PolicyDump (the SP's Flag='10' branch does not read @SearchType).
/// </summary>
public static class ClaimMisClaimType
{
    public const string Received = "In";
    public const string Approved = "St";
    public const string Pending = "Pe";
    public const string ReimbursementIntimation = "Re";
    public const string Rejection = "Rep";
}
