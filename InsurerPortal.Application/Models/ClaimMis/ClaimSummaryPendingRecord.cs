namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>Flag='5', SearchType='Pe' (Claims Pending summary) - adds Liability Amount.</summary>
public sealed record ClaimSummaryPendingRecord(
    int SrNo,
    string BodoName,
    int NoOfClaims,
    string ClaimAmount,
    string LiabilityAmount);
