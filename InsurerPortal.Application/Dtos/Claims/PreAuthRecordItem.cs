namespace InsurerPortal.Application.Dtos.Claims;

public sealed record PreAuthRecordItem(
    string FileNo,
    string IntimationDate,
    string PolicyNo,
    string Status,
    string EmpCode,
    string CardNo,
    string PatientName,
    string ProposerName,
    string ApprovedAmount,
    string ApprovedDate,
    string AdmissionDate,
    string HospitalName,
    string HospitalAddress,
    string Disease,
    string CodeNo,
    string MemberCode,
    bool IsFurcl);
