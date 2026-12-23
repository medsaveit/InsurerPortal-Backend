namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>Flag='4', SearchType='Pe' (Claims Pending).</summary>
public sealed record ClaimDetailPendingRecord(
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
    string ClaimAmount,
    string LiabilityAmount,
    string Disease,
    string Hospital,
    string PolicyType,
    string MemberCode,
    string ClaimCodeNo);
