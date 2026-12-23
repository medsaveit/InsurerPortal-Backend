namespace InsurerPortal.Application.Dtos.ClaimMis;

public sealed record ClaimSummaryApprovedItem(
    int SrNo,
    string BodoName,
    int NoOfClaims,
    string ClaimAmount,
    string ApproveAmount);
