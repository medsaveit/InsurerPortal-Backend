using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Application.Services.Auth;
using InsurerPortal.Tests.Support.Auth;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Unit.Auth;

public class LicCustomerLoginServiceTests
{
    private static LicCustomerLoginService CreateService() =>
        new(new FakeLicCustomerLoginRepository(), new CapturingTokenService());

    private static LicCustomerLoginCommand Valid() =>
        new(FakeLicCustomerLoginRepository.PolicyNumber, FakeLicCustomerLoginRepository.DateOfBirth);

    [Fact]
    public async Task Valid_policy_and_birth_date_return_the_customer_and_a_token()
    {
        var result = await CreateService().LoginAsync(Valid());

        Assert.Equal(FakeLicCustomerLoginRepository.CoveredPerson, result.CoveredPersonName);
        Assert.Equal(FakeLicCustomerLoginRepository.PolicyNumber, result.User.PolicyNumber);
        Assert.Equal("Lic", result.User.Portal);
        Assert.Equal(string.Empty, result.User.GroupLogin);
        Assert.Equal("stub-token", result.Token.Value);
    }

    [Fact]
    public async Task Login_trims_spaces_around_the_values()
    {
        var result = await CreateService().LoginAsync(new LicCustomerLoginCommand("  115092501 ", " 21121964  "));

        Assert.Equal("115092501", result.User.PolicyNumber);
    }

    [Fact]
    public async Task Unknown_policy_or_wrong_birth_date_is_unauthorized()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            service.LoginAsync(new LicCustomerLoginCommand("999", FakeLicCustomerLoginRepository.DateOfBirth)));
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            service.LoginAsync(new LicCustomerLoginCommand(FakeLicCustomerLoginRepository.PolicyNumber, "01011990")));
    }

    [Theory]
    [InlineData("1964-12-21")]
    [InlineData("211264")]
    [InlineData("31022000")]
    [InlineData("abcdefgh")]
    public async Task Birth_date_that_is_not_a_real_DDMMYYYY_date_fails_validation(string dob)
    {
        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            CreateService().LoginAsync(new LicCustomerLoginCommand(FakeLicCustomerLoginRepository.PolicyNumber, dob)));

        Assert.True(ex.Errors.ContainsKey(nameof(LicCustomerLoginCommand.DateOfBirth)));
    }

    [Fact]
    public async Task Empty_fields_fail_validation_for_each_field()
    {
        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            CreateService().LoginAsync(new LicCustomerLoginCommand(" ", "")));

        Assert.True(ex.Errors.ContainsKey(nameof(LicCustomerLoginCommand.PolicyNumber)));
        Assert.True(ex.Errors.ContainsKey(nameof(LicCustomerLoginCommand.DateOfBirth)));
    }

    private sealed class CapturingTokenService : IAccessTokenService
    {
        public AccessToken Create(AuthenticatedUser user) => new("stub-token", DateTime.UtcNow.AddMinutes(30));
    }
}
