namespace InsurerPortal.Application.Dtos.ClaimMis;

/// <summary>Exactly one list is populated, matching the request's ReportType + ClaimType combination.</summary>
public sealed record ClaimMisSearchResponse(
    IReadOnlyList<ClaimDetailReceivedItem>? DetailReceived = null,
    IReadOnlyList<ClaimDetailApprovedItem>? DetailApproved = null,
    IReadOnlyList<ClaimDetailPendingItem>? DetailPending = null,
    IReadOnlyList<ClaimDetailReimbursementItem>? DetailReimbursement = null,
    IReadOnlyList<ClaimDetailRejectionItem>? DetailRejection = null,
    IReadOnlyList<ClaimSummaryItem>? Summary = null,
    IReadOnlyList<ClaimSummaryApprovedItem>? SummaryApproved = null,
    IReadOnlyList<ClaimSummaryPendingItem>? SummaryPending = null,
    IReadOnlyList<ClaimPolicyDumpItem>? PolicyDump = null);
