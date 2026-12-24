using System.Collections.Frozen;
using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Claims;
using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Domain.Users;

namespace InsurerPortal.Application.Services.Claims;

/// <summary>
/// Executes Pre-Auth Status searches with server-authoritative validation.
/// Profile (company, office codes) is always re-fetched from the SP rather than trusting client input,
/// preventing tampering with office-scoping filters. Validation logic matches login type requirements
/// (e.g., INSBO always requires a branch office; INSPR never requires regional office).
/// </summary>
public sealed class SearchPreAuthService(IPreAuthRepository repository, ICurrentUser currentUser)
{
    // Login types that require regional office to be specified during search
    private static readonly FrozenSet<string> RequiresRegionalOffice = new[]
    {
        UserGroupCodes.RegionalOffice,
        UserGroupCodes.DivisionalOffice,
        UserGroupCodes.BranchOffice,
        UserGroupCodes.HeadOffice,
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    public async Task<IReadOnlyList<PreAuthRecord>> ExecuteAsync(
        PreAuthSearchQuery query,
        CancellationToken cancellationToken = default)
    {
        var loginId = currentUser.LoginId;
        var (profile, _) = await repository.GetBootstrapAsync(loginId, cancellationToken);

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

        return await repository.SearchAsync(loginId, profile, query, cancellationToken);
    }

    /// <summary>
    /// Executes a Claims Audit search (legacy "Claims Audit" page, InsurerPages/ViewClaimDoc.aspx).
    /// LoginType (grplogin) is re-fetched from the bootstrap SP, never trusted from the client.
    /// </summary>
    public async Task<IReadOnlyList<ClaimAuditRecord>> ExecuteClaimAuditAsync(
        string searchValue,
        ClaimAuditSearchType searchType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchValue))
        {
            throw new ValidationException(nameof(searchValue), "Please enter File No., Policy No. or IC Claim No.");
        }

        var loginId = currentUser.LoginId;
        var (profile, _) = await repository.GetBootstrapAsync(loginId, cancellationToken);

        return await repository.SearchClaimAuditAsync(loginId, profile.LoginType, searchValue.Trim(), searchType, cancellationToken);
    }
}
