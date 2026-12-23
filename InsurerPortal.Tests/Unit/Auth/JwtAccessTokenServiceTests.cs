using System.IdentityModel.Tokens.Jwt;
using System.Text;
using InsurerPortal.Infrastructure.Security.Auth;
using InsurerPortal.Tests.Support;
using InsurerPortal.Tests.Support.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Unit.Auth;

public class JwtAccessTokenServiceTests
{
    private static readonly DateTime Now = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    private static JwtAccessTokenService CreateService() =>
        new(Options.Create(new JwtOptions
        {
            Issuer = TestJwtSettings.Issuer,
            Audience = TestJwtSettings.Audience,
            SigningKey = TestJwtSettings.SigningKey,
            ExpiryMinutes = 480,
        }), new FixedDateTimeProvider(Now));

    [Fact]
    public void Create_token_carries_expected_claims_and_expiry()
    {
        var token = CreateService().Create(new AuthenticatedUser("ravi", "Lic", "BO001", "INSHO"));

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token.Value);
        Assert.Equal("ravi", jwt.Claims.First(c => c.Type == "loginId").Value);
        Assert.Equal("Lic", jwt.Claims.First(c => c.Type == "portal").Value);
        Assert.Equal("INSHO", jwt.Claims.First(c => c.Type == "group").Value);
        Assert.Equal(Now.AddMinutes(480), token.ExpiresAtUtc);
    }

    [Fact]
    public void Create_token_includes_level_company_and_branch_only_when_present()
    {
        var full = new JwtSecurityTokenHandler().ReadJwtToken(CreateService()
            .Create(new AuthenticatedUser("ins01", "Insurer", "", "INSHO", "1", "NIA", "BR01", "115092501")).Value);
        Assert.Equal("115092501", full.Claims.First(c => c.Type == "polNo").Value);
        Assert.Equal("1", full.Claims.First(c => c.Type == "level").Value);
        Assert.Equal("NIA", full.Claims.First(c => c.Type == "insCompany").Value);
        Assert.Equal("BR01", full.Claims.First(c => c.Type == "branch").Value);

        var minimal = new JwtSecurityTokenHandler().ReadJwtToken(CreateService()
            .Create(new AuthenticatedUser("ravi", "Lic", "BO001", "INSHO")).Value);
        Assert.DoesNotContain(minimal.Claims, c => c.Type is "level" or "insCompany" or "branch" or "polNo");
    }

    [Fact]
    public void Create_token_validates_with_same_key_and_fails_with_another()
    {
        var token = CreateService().Create(new AuthenticatedUser("ravi", "Lic", "BO001", "INSHO"));

        var parameters = new TokenValidationParameters
        {
            ValidIssuer = TestJwtSettings.Issuer,
            ValidAudience = TestJwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestJwtSettings.SigningKey)),
            ValidateLifetime = false,
        };
        var principal = new JwtSecurityTokenHandler()
            .ValidateToken(token.Value, parameters, out _);
        Assert.Equal("ravi", principal.FindFirst("loginId")?.Value);

        var wrongKey = new TokenValidationParameters
        {
            ValidIssuer = TestJwtSettings.Issuer,
            ValidAudience = TestJwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("another-signing-key-0123456789-abcdefgh")),
            ValidateLifetime = false,
        };
        Assert.ThrowsAny<Exception>(() => new JwtSecurityTokenHandler().ValidateToken(token.Value, wrongKey, out _));
    }
}
