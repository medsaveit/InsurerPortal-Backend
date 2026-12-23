using InsurerPortal.Application.Interfaces.ClaimMis;
using InsurerPortal.Application.Models.ClaimMis;
using InsurerPortal.Application.Models.Claims;

namespace InsurerPortal.Tests.Support.ClaimMis;

public sealed class FakeClaimMisRepository : IClaimMisRepository
{
    public PreAuthProfile? LastProfile { get; private set; }

    public ClaimMisSearchQuery? LastQuery { get; private set; }

    public string? LastMethodCalled { get; private set; }

    public Task<IReadOnlyList<ClaimDetailReceivedRecord>> SearchDetailReceivedAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        Record("DetailReceived", profile, query);
        return Task.FromResult<IReadOnlyList<ClaimDetailReceivedRecord>>([]);
    }

    public Task<IReadOnlyList<ClaimDetailApprovedRecord>> SearchDetailApprovedAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        Record("DetailApproved", profile, query);
        return Task.FromResult<IReadOnlyList<ClaimDetailApprovedRecord>>([]);
    }

    public Task<IReadOnlyList<ClaimDetailPendingRecord>> SearchDetailPendingAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        Record("DetailPending", profile, query);
        return Task.FromResult<IReadOnlyList<ClaimDetailPendingRecord>>([]);
    }

    public Task<IReadOnlyList<ClaimDetailReimbursementRecord>> SearchDetailReimbursementAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        Record("DetailReimbursement", profile, query);
        return Task.FromResult<IReadOnlyList<ClaimDetailReimbursementRecord>>([]);
    }

    public Task<IReadOnlyList<ClaimDetailRejectionRecord>> SearchDetailRejectionAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        Record("DetailRejection", profile, query);
        return Task.FromResult<IReadOnlyList<ClaimDetailRejectionRecord>>([]);
    }

    public Task<IReadOnlyList<ClaimSummaryRecord>> SearchSummaryAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        Record("Summary", profile, query);
        return Task.FromResult<IReadOnlyList<ClaimSummaryRecord>>([]);
    }

    public Task<IReadOnlyList<ClaimSummaryApprovedRecord>> SearchSummaryApprovedAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        Record("SummaryApproved", profile, query);
        return Task.FromResult<IReadOnlyList<ClaimSummaryApprovedRecord>>([]);
    }

    public Task<IReadOnlyList<ClaimSummaryPendingRecord>> SearchSummaryPendingAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        Record("SummaryPending", profile, query);
        return Task.FromResult<IReadOnlyList<ClaimSummaryPendingRecord>>([]);
    }

    public Task<IReadOnlyList<ClaimPolicyDumpRecord>> SearchPolicyDumpAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        Record("PolicyDump", profile, query);
        return Task.FromResult<IReadOnlyList<ClaimPolicyDumpRecord>>([]);
    }

    private void Record(string method, PreAuthProfile profile, ClaimMisSearchQuery query)
    {
        LastMethodCalled = method;
        LastProfile = profile;
        LastQuery = query;
    }
}
