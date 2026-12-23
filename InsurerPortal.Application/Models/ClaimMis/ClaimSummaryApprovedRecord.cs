namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>Flag='5', SearchType='St' (Claims Approved summary) - adds Approve Amount.</summary>
public sealed record ClaimSummaryApprovedRecord(
    int SrNo,
    string BodoName,
    int NoOfClaims,
    string ClaimAmount,
    string ApproveAmount);
