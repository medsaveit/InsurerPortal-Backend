using InsurerPortal.Application.Models.Claims;

namespace InsurerPortal.Application.Dtos.Claims;

public sealed record ClaimAuditSearchRequest(string SearchValue, ClaimAuditSearchType SearchType);
