namespace InsurerPortal.Application.Dtos.ClaimMis;

public sealed record ClaimSummaryItem(
    int SrNo,
    string BodoName,
    int NoOfClaims,
    string ClaimAmount);
