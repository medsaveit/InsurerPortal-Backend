using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Application.Services.Auth;
using InsurerPortal.Domain.Users;
using InsurerPortal.Tests.Support.Auth;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Unit.Auth;

public class PortalLoginServiceTests
{
    private static PortalLoginService CreateService() =>
        new(new FakePortalLoginRepository(), new StubTokenService());

    private static PortalLoginCommand Command(string user, string password = FakePortalLoginRepository.Password) =>
        new(user, password);

    [Fact]
    public async Task Insurer_login_returns_user_with_group_company_and_token()
    {
        var result = await CreateService().LoginAsync(PortalType.Insurer, Command(FakePortalLoginRepository.InsurerUser));

        Assert.Equal("INS01", result.User.UserName);
        Assert.Equal("Insurer", result.User.Portal);
        Assert.Equal("INSHO", result.User.GroupLogin);
        Assert.Equal("NIA", result.User.InsuranceCompany);
        Assert.Equal("stub-token", result.Token.Value);
        Assert.False(result.PasswordChangeRequired);
    }

    [Fact]
    public async Task Agent_login_keeps_the_branch()
    {
        var result = await CreateService().LoginAsync(PortalType.Agent, Command(FakePortalLoginRepository.AgentUser));

        Assert.Equal("Agent", result.User.Portal);
        Assert.Equal("BR02", result.User.Branch);
    }

    [Fact]
    public async Task Login_trims_spaces_around_the_credentials()
    {
        var result = await CreateService().LoginAsync(PortalType.Insurer, new PortalLoginCommand("  ins01  ", "  Pass@123  "));

        Assert.Equal("INS01", result.User.UserName);
    }

    [Fact]
    public async Task First_time_user_is_asked_to_change_the_password()
    {
        var result = await CreateService().LoginAsync(PortalType.Insurer, Command(FakePortalLoginRepository.FirstTimeUser));

        Assert.True(result.PasswordChangeRequired);
    }

    [Fact]
    public async Task Wrong_password_or_unknown_user_is_unauthorized()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            service.LoginAsync(PortalType.Insurer, Command(FakePortalLoginRepository.InsurerUser, "wrong")));
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            service.LoginAsync(PortalType.Insurer, Command("nobody")));
    }

    [Fact]
    public async Task User_that_is_not_authorised_is_forbidden()
    {
        await Assert.ThrowsAsync<ForbiddenException>(() =>
            CreateService().LoginAsync(PortalType.Insurer, Command(FakePortalLoginRepository.NotAuthorisedUser)));
    }

    [Fact]
    public async Task Agent_cannot_sign_in_to_the_insurer_portal_and_the_reverse()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.LoginAsync(PortalType.Insurer, Command(FakePortalLoginRepository.AgentUser)));
        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.LoginAsync(PortalType.Agent, Command(FakePortalLoginRepository.InsurerUser)));
    }

    [Fact]
    public async Task Empty_fields_fail_validation_for_each_field()
    {
        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            CreateService().LoginAsync(PortalType.Insurer, Command("  ", "")));

        Assert.True(ex.Errors.ContainsKey(nameof(PortalLoginCommand.UserName)));
        Assert.True(ex.Errors.ContainsKey(nameof(PortalLoginCommand.Password)));
    }

    [Fact]
    public async Task Too_long_user_id_or_password_fails_validation_like_the_legacy_page()
    {
        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            CreateService().LoginAsync(PortalType.Insurer, Command(new string('a', 41), new string('b', 17))));

        Assert.Equal("Incorrect user id.", ex.Errors[nameof(PortalLoginCommand.UserName)][0]);
        Assert.Equal("Incorrect password.", ex.Errors[nameof(PortalLoginCommand.Password)][0]);
    }

    private sealed class StubTokenService : IAccessTokenService
    {
        public AccessToken Create(AuthenticatedUser user) => new("stub-token", DateTime.UtcNow.AddMinutes(30));
    }
}
