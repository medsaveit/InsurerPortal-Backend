using System.Collections.Frozen;
using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Claims;
using InsurerPortal.Application.Interfaces.ClaimMis;
using InsurerPortal.Application.Models.ClaimMis;
using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Domain.Users;

namespace InsurerPortal.Application.Services.ClaimMis;

/// <summary>
/// Executes Claims MIS searches (legacy "CLAIM MIS" page). Profile is always re-fetched from the SP
/// (never trusted from the client), matching <see cref="Services.Claims.SearchPreAuthService"/>.
///
/// One legacy quirk this replicates deliberately: for an INSHO login with a specific branch office
/// selected (not "All"), the SP's claim filters key off that BRANCH's own BRID, not the head-office
/// user's own profile Brid (which spans every branch and would filter out everything). The branch's
/// BRID is looked up the same way the branch-office dropdown itself was populated (Flag='3').
/// </summary>
public sealed class SearchClaimMisService(
    IClaimMisRepository repository,
    IPreAuthRepository preAuthRepository,
    ICurrentUser currentUser)
{
    private static readonly FrozenSet<string> RequiresRegionalOffice = new[]
    {
        UserGroupCodes.RegionalOffice,
        UserGroupCodes.DivisionalOffice,
        UserGroupCodes.BranchOffice,
        UserGroupCodes.HeadOffice,
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    public async Task<ClaimMisSearchResult> ExecuteAsync(ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var loginId = currentUser.LoginId;
        var (profile, _) = await preAuthRepository.GetBootstrapAsync(loginId, cancellationToken);

        if (string.IsNullOrWhiteSpace(profile.CompanyCode))
        {
            throw new ValidationException(nameof(profile.CompanyCode), "Please select company.");
        }

        if (RequiresRegionalOffice.Contains(profile.LoginType) && string.IsNullOrWhiteSpace(query.RegionalOfficeCode))
        {
            throw new ValidationException(nameof(query.RegionalOfficeCode), "Please select regional office.");
        }

        if (profile.LoginType.Equals(UserGroupCodes.BranchOffice, StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrWhiteSpace(query.BranchOfficeCode))
        {
            throw new ValidationException(nameof(query.BranchOfficeCode), "Please select branch/divisional office.");
        }

        if (query.ReportType == ClaimMisReportType.PolicyDump && string.IsNullOrWhiteSpace(query.PolicyNo))
        {
            throw new ValidationException(nameof(query.PolicyNo), "Please enter policy no.");
        }

        var effectiveProfile = await ResolveEffectiveProfileAsync(loginId, profile, query, cancellationToken);

        return query.ReportType switch
        {
            ClaimMisReportType.PolicyDump => new ClaimMisSearchResult(
                PolicyDump: await repository.SearchPolicyDumpAsync(loginId, effectiveProfile, query, cancellationToken)),

            ClaimMisReportType.Summary => query.ClaimType switch
            {
                ClaimMisClaimType.Approved => new ClaimMisSearchResult(
                    SummaryApproved: await repository.SearchSummaryApprovedAsync(loginId, effectiveProfile, query, cancellationToken)),
                ClaimMisClaimType.Pending => new ClaimMisSearchResult(
                    SummaryPending: await repository.SearchSummaryPendingAsync(loginId, effectiveProfile, query, cancellationToken)),
                _ => new ClaimMisSearchResult(
                    Summary: await repository.SearchSummaryAsync(loginId, effectiveProfile, query, cancellationToken)),
            },

            _ => query.ClaimType switch
            {
                ClaimMisClaimType.Approved => new ClaimMisSearchResult(
                    DetailApproved: await repository.SearchDetailApprovedAsync(loginId, effectiveProfile, query, cancellationToken)),
                ClaimMisClaimType.Pending => new ClaimMisSearchResult(
                    DetailPending: await repository.SearchDetailPendingAsync(loginId, effectiveProfile, query, cancellationToken)),
                ClaimMisClaimType.ReimbursementIntimation => new ClaimMisSearchResult(
                    DetailReimbursement: await repository.SearchDetailReimbursementAsync(loginId, effectiveProfile, query, cancellationToken)),
                ClaimMisClaimType.Rejection => new ClaimMisSearchResult(
                    DetailRejection: await repository.SearchDetailRejectionAsync(loginId, effectiveProfile, query, cancellationToken)),
                _ => new ClaimMisSearchResult(
                    DetailReceived: await repository.SearchDetailReceivedAsync(loginId, effectiveProfile, query, cancellationToken)),
            },
        };
    }

    private async Task<PreAuthProfile> ResolveEffectiveProfileAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken)
    {
        var isHeadOfficeWithSpecificBranch =
            profile.LoginType.Equals(UserGroupCodes.HeadOffice, StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrWhiteSpace(query.BranchOfficeCode)
            && !query.BranchOfficeCode.Equals("All", StringComparison.OrdinalIgnoreCase);

        if (!isHeadOfficeWithSpecificBranch)
        {
            return profile;
        }

        var branchOffices = await preAuthRepository.GetBranchOfficesAsync(loginId, profile, query.RegionalOfficeCode, cancellationToken);
        var selected = branchOffices.FirstOrDefault(b => b.Code.Equals(query.BranchOfficeCode, StringComparison.OrdinalIgnoreCase));

        return selected is null ? profile : profile with { Brid = selected.Brid };
    }
}
