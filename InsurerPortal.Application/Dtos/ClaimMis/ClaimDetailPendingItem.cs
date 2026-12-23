namespace InsurerPortal.Application.Dtos.ClaimMis;

public sealed record ClaimDetailPendingItem(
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
