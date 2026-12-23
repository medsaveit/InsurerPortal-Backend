namespace InsurerPortal.Application.Models.Claims;

public sealed record PreAuthRecord(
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
