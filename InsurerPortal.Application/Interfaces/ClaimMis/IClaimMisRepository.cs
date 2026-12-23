using InsurerPortal.Application.Models.ClaimMis;
using InsurerPortal.Application.Models.Claims;

namespace InsurerPortal.Application.Interfaces.ClaimMis;

/// <summary>
/// Data access for the Claims MIS page (legacy "CLAIM MIS" / InsurerPages/ClaimStatus.aspx) via
/// usp_InsurerClaimStatus. Filter/office-list lookups (Flag='1'/'2'/'3') are shared with Pre-Auth
/// Status and already live on <see cref="IPreAuthRepository"/>; this interface covers only the
/// Claims MIS-specific search branches (Flag='4' detail, '5' summary, '10' policy dump).
/// </summary>
public interface IClaimMisRepository
{
    Task<IReadOnlyList<ClaimDetailReceivedRecord>> SearchDetailReceivedAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClaimDetailApprovedRecord>> SearchDetailApprovedAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClaimDetailPendingRecord>> SearchDetailPendingAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClaimDetailReimbursementRecord>> SearchDetailReimbursementAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClaimDetailRejectionRecord>> SearchDetailRejectionAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClaimSummaryRecord>> SearchSummaryAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClaimSummaryApprovedRecord>> SearchSummaryApprovedAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClaimSummaryPendingRecord>> SearchSummaryPendingAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClaimPolicyDumpRecord>> SearchPolicyDumpAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default);
}
