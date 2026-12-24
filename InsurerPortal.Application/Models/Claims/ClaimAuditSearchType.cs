namespace InsurerPortal.Application.Models.Claims;

/// <summary>Maps to Usp_getInsurerClaimDetail's @Flag parameter ('0'/'1'/'2').</summary>
public enum ClaimAuditSearchType
{
    FileNo,
    PolicyNo,
    IcClaimNo,
}
