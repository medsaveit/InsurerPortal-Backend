using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Application.Services.Auth;
using InsurerPortal.Tests.Support.MpPower;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Unit.MpPower;

public class MpPowerLoginServiceTests
{
    private static readonly DateTime Start = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    private readonly FakeSmsSender _sms = new();
    private readonly MutableClock _clock = new(Start);
    private readonly InMemoryOtpChallengeStore _store = new();
    private readonly MpPowerLoginService _service;

    public MpPowerLoginServiceTests()
    {
        _service = new MpPowerLoginService(
            new FakeMpPowerLoginRepository(),
            new FakeMpPowerRegistrationRepository(),
            _store,
            _sms,
            new StubTokenService(),
            _clock);
    }

    private static MpPowerLoginCommand Command(string user, string password = FakeMpPowerLoginRepository.Password) =>
        new(user, password, FakeMpPowerLoginRepository.Company);

    [Fact]
    public async Task Registered_user_signs_in_without_an_otp()
    {
        var result = await _service.LoginAsync(Command(FakeMpPowerLoginRepository.RegisteredUser));

        Assert.False(result.OtpRequired);
        Assert.Equal("stub-token", result.Token!.Value);
        Assert.Equal("MpPower", result.User!.Portal);
        Assert.Equal(0, _sms.SendCount);
    }

    [Fact]
    public async Task New_user_gets_an_otp_sent_to_the_mobile_on_file_and_no_token()
    {
        var result = await _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser));

        Assert.True(result.OtpRequired);
        Assert.Null(result.Token);
        Assert.Equal("****210", result.MaskedMobile);
        Assert.Equal(FakeMpPowerLoginRepository.MobileOnFile, _sms.LastMobile);
        Assert.Matches("^[0-9]{6}$", _sms.LastCode);
    }

    [Fact]
    public async Task Correct_otp_completes_the_sign_in()
    {
        var step = await _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser));

        var result = _service.VerifyOtp(step.ChallengeId!, _sms.LastCode!);

        Assert.False(result.OtpRequired);
        Assert.Equal("MP01", result.User!.UserName);
        Assert.Equal("stub-token", result.Token!.Value);
    }

    [Fact]
    public async Task Otp_can_be_used_only_once()
    {
        var step = await _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser));
        _service.VerifyOtp(step.ChallengeId!, _sms.LastCode!);

        Assert.Throws<UnauthorizedException>(() => _service.VerifyOtp(step.ChallengeId!, _sms.LastCode!));
    }

    [Fact]
    public async Task Wrong_otp_is_a_validation_error_and_the_correct_one_still_works()
    {
        var step = await _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser));
        var wrong = _sms.LastCode == "000000" ? "111111" : "000000";

        var ex = Assert.Throws<ValidationException>(() => _service.VerifyOtp(step.ChallengeId!, wrong));
        Assert.True(ex.Errors.ContainsKey("Code"));

        var result = _service.VerifyOtp(step.ChallengeId!, _sms.LastCode!);
        Assert.False(result.OtpRequired);
    }

    [Fact]
    public async Task Five_wrong_attempts_end_the_challenge()
    {
        var step = await _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser));
        var wrong = _sms.LastCode == "000000" ? "111111" : "000000";

        for (var i = 0; i < MpPowerLoginService.MaxOtpAttempts; i++)
        {
            Assert.Throws<ValidationException>(() => _service.VerifyOtp(step.ChallengeId!, wrong));
        }

        Assert.Throws<UnauthorizedException>(() => _service.VerifyOtp(step.ChallengeId!, _sms.LastCode!));
    }

    [Fact]
    public async Task Otp_expires_after_five_minutes()
    {
        var step = await _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser));
        _clock.UtcNow = Start.AddMinutes(5).AddSeconds(1);

        Assert.Throws<UnauthorizedException>(() => _service.VerifyOtp(step.ChallengeId!, _sms.LastCode!));
    }

    [Fact]
    public async Task Resend_replaces_the_code_so_the_old_one_stops_working()
    {
        var step = await _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser));
        var oldCode = _sms.LastCode!;

        await _service.ResendOtpAsync(step.ChallengeId!);
        var newCode = _sms.LastCode!;

        if (oldCode != newCode)
        {
            Assert.Throws<ValidationException>(() => _service.VerifyOtp(step.ChallengeId!, oldCode));
        }

        Assert.False(_service.VerifyOtp(step.ChallengeId!, newCode).OtpRequired);
    }

    [Fact]
    public async Task Resend_is_limited_to_three_times()
    {
        var step = await _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser));

        for (var i = 0; i < MpPowerLoginService.MaxOtpResends; i++)
        {
            await _service.ResendOtpAsync(step.ChallengeId!);
        }

        await Assert.ThrowsAsync<ValidationException>(() => _service.ResendOtpAsync(step.ChallengeId!));
    }

    [Fact]
    public async Task When_the_sms_gateway_fails_the_login_returns_503_and_no_challenge_is_left()
    {
        _sms.FailNext = true;

        var ex = await Assert.ThrowsAsync<ServiceUnavailableException>(() =>
            _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser)));

        Assert.Contains("Could not send", ex.Message);
        Assert.Equal(0, _store.Count);
    }

    [Fact]
    public async Task Mobile_number_that_is_not_valid_is_rejected_before_sending()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.LoginAsync(Command(FakeMpPowerLoginRepository.BadMobileUser)));

        Assert.Equal(0, _sms.SendCount);
    }

    [Fact]
    public async Task Wrong_password_is_unauthorized()
    {
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _service.LoginAsync(Command(FakeMpPowerLoginRepository.NewUser, "wrong")));
    }

    [Fact]
    public async Task Group_that_is_not_allowed_on_mp_power_is_forbidden()
    {
        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.LoginAsync(Command(FakeMpPowerLoginRepository.AgentGroupUser)));
    }

    [Fact]
    public async Task Unauthorised_account_is_forbidden()
    {
        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.LoginAsync(Command(FakeMpPowerLoginRepository.NotAuthorisedUser)));
    }

    [Fact]
    public async Task Company_is_required()
    {
        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            _service.LoginAsync(new MpPowerLoginCommand(FakeMpPowerLoginRepository.NewUser, FakeMpPowerLoginRepository.Password, " ")));

        Assert.True(ex.Errors.ContainsKey(nameof(MpPowerLoginCommand.CompanyCode)));
    }

    private sealed class StubTokenService : IAccessTokenService
    {
        public AccessToken Create(AuthenticatedUser user) => new("stub-token", DateTime.UtcNow.AddMinutes(30));
    }
}
