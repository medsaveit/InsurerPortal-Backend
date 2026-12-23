namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>
/// Flag='4', SearchType='In' (Claims Received). ClaimNo/IcClaimNo are empty for the MPADMIN1-3
/// logins, matching the legacy SP's two alternate SELECT branches for that SearchType.
/// </summary>
public sealed record ClaimDetailReceivedRecord(
    string EmpCode,
    string FileNo,
    string ClaimNo,
    string IcClaimNo,
    string PolicyNo,
    string CardNo,
    string PatientName,
    string ProposerName,
    string AdmissionDate,
    string DischargeDate,
    string Status,
    string AmountClaimed,
    string AmountApproved,
    string ApprovedDate,
    string UtrDate,
    string UtrNo,
    string Disease,
    string Hospital,
    string PolicyType,
    string PolicyInceptionDate,
    string ClaimType);
