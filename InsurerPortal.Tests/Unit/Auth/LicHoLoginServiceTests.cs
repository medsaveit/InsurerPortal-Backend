using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Application.Services.Auth;
using InsurerPortal.Domain.Users;
using InsurerPortal.Infrastructure.Security.Auth;
using InsurerPortal.Tests.Support.Auth;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Unit.Auth;

public class LicHoLoginServiceTests
{
    private static LicHoLoginService CreateService(ILicHoLoginRepository? repository = null) =>
        new(repository ?? new FakeLicHoLoginRepository(), new LegacyPasswordEncoder(), new StubTokenService());

    [Fact]
    public async Task Login_with_valid_credentials_returns_user_and_token()
    {
        var service = CreateService();

        var result = await service.LoginAsync(new LicHoLoginCommand(FakeLicHoLoginRepository.ValidUser, FakeLicHoLoginRepository.ValidPassword));

        Assert.Equal(FakeLicHoLoginRepository.ValidUser, result.User.UserName);
        Assert.Equal(PortalType.Lic.ToString(), result.User.Portal);
        Assert.Equal("BO001", result.User.BodoCode);
        Assert.Equal("stub-token", result.Token.Value);
    }

    [Fact]
    public async Task Login_trims_spaces_like_legacy_page()
    {
        var service = CreateService();

        var result = await service.LoginAsync(new LicHoLoginCommand("  ravi  ", "  secret  "));

        Assert.Equal("ravi", result.User.UserName);
    }

    [Fact]
    public async Task Login_with_wrong_password_throws_unauthorized()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            service.LoginAsync(new LicHoLoginCommand("ravi", "wrong")));
    }

    [Fact]
    public async Task Login_with_empty_fields_throws_validation_for_each_field()
    {
        var service = CreateService();

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            service.LoginAsync(new LicHoLoginCommand("   ", "")));

        Assert.True(ex.Errors.ContainsKey(nameof(LicHoLoginCommand.UserName)));
        Assert.True(ex.Errors.ContainsKey(nameof(LicHoLoginCommand.Password)));
    }

    private sealed class StubTokenService : IAccessTokenService
    {
        public AccessToken Create(AuthenticatedUser user) => new("stub-token", DateTime.UtcNow.AddHours(1));
    }
}
