namespace InsurerPortal.Application.Dtos.ClaimMis;

public sealed record ClaimSummaryPendingItem(
    int SrNo,
    string BodoName,
    int NoOfClaims,
    string ClaimAmount,
    string LiabilityAmount);
