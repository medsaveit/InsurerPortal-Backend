namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>Flag='4', SearchType='Rep' (Rejection). Status is always "Rejection".</summary>
public sealed record ClaimDetailRejectionRecord(
    int SrNo,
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
    string ClaimType,
    string RejectionReason);
