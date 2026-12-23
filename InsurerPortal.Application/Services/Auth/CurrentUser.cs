using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Domain.Users;
using InsurerPortal.Application.Models.Auth;
using Microsoft.AspNetCore.Http;

namespace InsurerPortal.Application.Services.Auth;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public string LoginId => GetClaim(ClaimNames.LoginId);

    public UserGroup Group => UserGroupCodes.FromCode(GetClaim(ClaimNames.Group));

    public string Level => GetClaim(ClaimNames.Level);

    public string InsuranceCompany => GetClaim(ClaimNames.InsuranceCompany);

    public PortalType? Portal =>
        Enum.TryParse<PortalType>(GetClaim(ClaimNames.Portal), ignoreCase: true, out var portal) ? portal : null;

    private string GetClaim(string type) =>
        _httpContextAccessor.HttpContext?.User.FindFirst(type)?.Value ?? string.Empty;
}
