namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>
/// Flag='5' base shape (BODO name, claim count, claim amount). Used for SearchType='In', 'Re' and
/// 'Rep' - the SP's summary branch only adds an extra amount column for 'St' and 'Pe'
/// (see <see cref="ClaimSummaryApprovedRecord"/> and <see cref="ClaimSummaryPendingRecord"/>),
/// so those three share this identical column set rather than three duplicate record types.
/// </summary>
public sealed record ClaimSummaryRecord(
    int SrNo,
    string BodoName,
    int NoOfClaims,
    string ClaimAmount);
