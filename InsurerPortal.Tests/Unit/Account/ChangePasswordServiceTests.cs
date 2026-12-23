using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Services.Account;
using InsurerPortal.Domain.Users;
using InsurerPortal.Tests.Support.Account;
using InsurerPortal.Application.Models.Account;

namespace InsurerPortal.Tests.Unit.Account;

public class ChangePasswordServiceTests
{
    private static ChangePasswordCommand Valid(string newPassword = "New@456") =>
        new(FakePasswordRepository.CurrentPassword, newPassword, newPassword);

    [Fact]
    public async Task Valid_change_updates_the_password_of_the_signed_in_user()
    {
        var repository = new FakePasswordRepository();
        var service = new ChangePasswordService(new FakeCurrentUser(), repository);

        await service.ChangeAsync(Valid());

        Assert.Equal("INS01", repository.LastLoginId);
        Assert.Equal("New@456", repository.LastNewPassword);
    }

    [Fact]
    public async Task Agent_can_change_the_password_too()
    {
        var service = new ChangePasswordService(new FakeCurrentUser { Portal = PortalType.Agent }, new FakePasswordRepository());

        await service.ChangeAsync(Valid());
    }

    [Fact]
    public async Task Wrong_current_password_is_a_validation_error_not_unauthorized()
    {
        var service = new ChangePasswordService(new FakeCurrentUser(), new FakePasswordRepository());

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            service.ChangeAsync(new ChangePasswordCommand("wrong", "New@456", "New@456")));

        Assert.True(ex.Errors.ContainsKey(nameof(ChangePasswordCommand.CurrentPassword)));
    }

    [Fact]
    public async Task Confirm_password_must_match()
    {
        var service = new ChangePasswordService(new FakeCurrentUser(), new FakePasswordRepository());

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            service.ChangeAsync(new ChangePasswordCommand(FakePasswordRepository.CurrentPassword, "New@456", "Other@456")));

        Assert.True(ex.Errors.ContainsKey(nameof(ChangePasswordCommand.ConfirmPassword)));
    }

    [Fact]
    public async Task New_password_longer_than_16_characters_is_rejected()
    {
        var service = new ChangePasswordService(new FakeCurrentUser(), new FakePasswordRepository());
        var tooLong = new string('a', 17);

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.ChangeAsync(Valid(tooLong)));

        Assert.True(ex.Errors.ContainsKey(nameof(ChangePasswordCommand.NewPassword)));
    }

    [Fact]
    public async Task Empty_fields_fail_validation_for_each_field()
    {
        var service = new ChangePasswordService(new FakeCurrentUser(), new FakePasswordRepository());

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            service.ChangeAsync(new ChangePasswordCommand("", " ", "")));

        Assert.Equal(3, ex.Errors.Count);
    }

    [Fact]
    public async Task Anonymous_user_is_unauthorized()
    {
        var service = new ChangePasswordService(new FakeCurrentUser { IsAuthenticated = false }, new FakePasswordRepository());

        await Assert.ThrowsAsync<UnauthorizedException>(() => service.ChangeAsync(Valid()));
    }

    [Theory]
    [InlineData(PortalType.Lic)]
    [InlineData(PortalType.MpPower)]
    [InlineData(PortalType.DirectOffice)]
    public async Task Other_portals_are_forbidden(PortalType portal)
    {
        var service = new ChangePasswordService(new FakeCurrentUser { Portal = portal }, new FakePasswordRepository());

        await Assert.ThrowsAsync<ForbiddenException>(() => service.ChangeAsync(Valid()));
    }
}
