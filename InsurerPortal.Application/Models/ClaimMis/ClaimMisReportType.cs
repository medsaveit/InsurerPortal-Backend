namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>
/// Maps to legacy rdoRptType values. Controls which usp_InsurerClaimStatus flag is used.
/// </summary>
public static class ClaimMisReportType
{
    public const string Detail = "D";
    public const string Summary = "S";
    public const string PolicyDump = "P";
}
