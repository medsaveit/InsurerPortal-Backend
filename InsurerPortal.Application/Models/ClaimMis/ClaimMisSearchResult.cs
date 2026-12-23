namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>
/// Exactly one property is populated, chosen by the query's ReportType + ClaimType combination
/// (see <see cref="Services.ClaimMis.SearchClaimMisService"/>). A tagged union would be cleaner in a
/// language that has one; this is the idiomatic C# equivalent for a result shape that genuinely varies
/// by 9 distinct report/claim-type combinations.
/// </summary>
public sealed record ClaimMisSearchResult(
    IReadOnlyList<ClaimDetailReceivedRecord>? DetailReceived = null,
    IReadOnlyList<ClaimDetailApprovedRecord>? DetailApproved = null,
    IReadOnlyList<ClaimDetailPendingRecord>? DetailPending = null,
    IReadOnlyList<ClaimDetailReimbursementRecord>? DetailReimbursement = null,
    IReadOnlyList<ClaimDetailRejectionRecord>? DetailRejection = null,
    IReadOnlyList<ClaimSummaryRecord>? Summary = null,
    IReadOnlyList<ClaimSummaryApprovedRecord>? SummaryApproved = null,
    IReadOnlyList<ClaimSummaryPendingRecord>? SummaryPending = null,
    IReadOnlyList<ClaimPolicyDumpRecord>? PolicyDump = null);
