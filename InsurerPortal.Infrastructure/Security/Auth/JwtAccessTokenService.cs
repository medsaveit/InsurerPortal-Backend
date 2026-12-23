using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Infrastructure.Security.Auth;

public sealed class JwtAccessTokenService : IAccessTokenService
{
    private readonly JwtOptions _options;
    private readonly IDateTimeProvider _clock;

    public JwtAccessTokenService(IOptions<JwtOptions> options, IDateTimeProvider clock)
    {
        _options = options.Value;
        _clock = clock;
    }

    public AccessToken Create(AuthenticatedUser user)
    {
        var now = _clock.UtcNow;
        var expires = now.AddMinutes(_options.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserName),
            new(ClaimNames.LoginId, user.UserName),
            new(ClaimNames.Portal, user.Portal),
            new(ClaimNames.Group, user.GroupLogin),
            new(ClaimNames.BodoCode, user.BodoCode),
        };
        AddIfPresent(claims, ClaimNames.Level, user.Level);
        AddIfPresent(claims, ClaimNames.InsuranceCompany, user.InsuranceCompany);
        AddIfPresent(claims, ClaimNames.Branch, user.Branch);
        AddIfPresent(claims, ClaimNames.PolicyNumber, user.PolicyNumber);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        var value = new JwtSecurityTokenHandler().WriteToken(token);
        return new AccessToken(value, expires);
    }

    private static void AddIfPresent(List<Claim> claims, string type, string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            claims.Add(new Claim(type, value));
        }
    }
}
