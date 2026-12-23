using System.Security.Cryptography;
using System.Text;
using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Domain.Users;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Services.Auth;

public sealed class MpPowerLoginService
{
    public static readonly TimeSpan OtpLifetime = TimeSpan.FromMinutes(5);
    public const int MaxOtpAttempts = 5;
    public const int MaxOtpResends = 3;

    private const int MaxUserNameLength = 40;
    private const int MaxPasswordLength = 16;
    private const int OtpLength = 6;
    private const string ExpiredMessage = "OTP expired or not found. Please sign in again.";

    private readonly IMpPowerLoginRepository _loginRepository;
    private readonly IMpPowerRegistrationRepository _registrationRepository;
    private readonly IOtpChallengeStore _store;
    private readonly ISmsSender _sms;
    private readonly IAccessTokenService _tokenService;
    private readonly IDateTimeProvider _clock;

    public MpPowerLoginService(
        IMpPowerLoginRepository loginRepository,
        IMpPowerRegistrationRepository registrationRepository,
        IOtpChallengeStore store,
        ISmsSender sms,
        IAccessTokenService tokenService,
        IDateTimeProvider clock)
    {
        _loginRepository = loginRepository;
        _registrationRepository = registrationRepository;
        _store = store;
        _sms = sms;
        _tokenService = tokenService;
        _clock = clock;
    }

    public async Task<MpPowerLoginResult> LoginAsync(MpPowerLoginCommand command, CancellationToken cancellationToken = default)
    {
        var userName = command.UserName?.Trim() ?? string.Empty;
        var password = command.Password?.Trim() ?? string.Empty;
        var companyCode = command.CompanyCode?.Trim() ?? string.Empty;
        ValidateLogin(userName, password, companyCode);

        var record = await _loginRepository.FindUserAsync(userName, password, companyCode, cancellationToken)
            ?? throw new UnauthorizedException("Invalid User ID or password.");

        if (!record.IsAuthorised)
        {
            throw new ForbiddenException("Your account is not authorised. Please contact the administrator.");
        }

        if (!PortalAccess.IsGroupAllowed(PortalType.MpPower, record.Group))
        {
            throw new ForbiddenException("Unauthorized access. Please contact the administrator.");
        }

        var user = new AuthenticatedUser(
            record.LoginId,
            PortalType.MpPower.ToString(),
            BodoCode: string.Empty,
            GroupLogin: record.Group,
            Level: record.Level,
            InsuranceCompany: record.InsuranceCompany,
            Branch: record.Branch);

        if (await _registrationRepository.IsRegisteredAsync(record.LoginId, cancellationToken))
        {
            return MpPowerLoginResult.SignedIn(user, _tokenService.Create(user), record.PasswordChangeRequired);
        }

        if (!MobileNumber.TryNormalize(record.MobileNo, out var mobile))
        {
            throw new ValidationException("MobileNo", "The mobile number on file is not valid. Please contact the administrator.");
        }

        var challengeId = Guid.NewGuid().ToString("N");
        var code = NewCode();
        _store.Save(challengeId, new OtpChallengeState(
            user,
            record.PasswordChangeRequired,
            mobile,
            HashCode(challengeId, code),
            _clock.UtcNow.Add(OtpLifetime),
            FailedAttempts: 0,
            ResendCount: 0));

        await SendOrFailAsync(challengeId, mobile, code, cancellationToken);
        return MpPowerLoginResult.OtpSent(challengeId, MobileNumber.Mask(mobile));
    }

    public MpPowerLoginResult VerifyOtp(string challengeId, string code)
    {
        var state = GetActiveChallenge(challengeId);

        var entered = code?.Trim() ?? string.Empty;
        if (!IsCodeFormat(entered))
        {
            throw new ValidationException("Code", "Enter the 6-digit OTP.");
        }

        if (!FixedEquals(state.CodeHash, HashCode(challengeId, entered)))
        {
            _store.Save(challengeId, state with { FailedAttempts = state.FailedAttempts + 1 });
            throw new ValidationException("Code", "Incorrect OTP.");
        }

        _store.Remove(challengeId);
        return MpPowerLoginResult.SignedIn(state.User, _tokenService.Create(state.User), state.PasswordChangeRequired);
    }

    public async Task<MpPowerLoginResult> ResendOtpAsync(string challengeId, CancellationToken cancellationToken = default)
    {
        var state = GetActiveChallenge(challengeId);

        if (state.ResendCount >= MaxOtpResends)
        {
            throw new ValidationException("Code", "OTP resend limit reached. Please sign in again.");
        }

        var code = NewCode();
        _store.Save(challengeId, state with
        {
            CodeHash = HashCode(challengeId, code),
            ExpiresAtUtc = _clock.UtcNow.Add(OtpLifetime),
            FailedAttempts = 0,
            ResendCount = state.ResendCount + 1,
        });

        await SendOrFailAsync(challengeId, state.Mobile, code, cancellationToken);
        return MpPowerLoginResult.OtpSent(challengeId, MobileNumber.Mask(state.Mobile));
    }

    private OtpChallengeState GetActiveChallenge(string challengeId)
    {
        var state = _store.Get(challengeId);
        if (state is null || _clock.UtcNow >= state.ExpiresAtUtc)
        {
            _store.Remove(challengeId);
            throw new UnauthorizedException(ExpiredMessage);
        }

        if (state.FailedAttempts >= MaxOtpAttempts)
        {
            _store.Remove(challengeId);
            throw new UnauthorizedException("Too many wrong attempts. Please sign in again.");
        }

        return state;
    }

    private async Task SendOrFailAsync(string challengeId, string mobile, string code, CancellationToken cancellationToken)
    {
        var sent = await _sms.SendOtpAsync(mobile, code, cancellationToken);
        if (!sent)
        {
            _store.Remove(challengeId);
            throw new ServiceUnavailableException("Could not send the OTP. Please try again.");
        }
    }

    private static void ValidateLogin(string userName, string password, string companyCode)
    {
        var errors = new Dictionary<string, string[]>();

        if (userName.Length == 0) errors[nameof(MpPowerLoginCommand.UserName)] = ["User ID is required."];
        else if (userName.Length > MaxUserNameLength) errors[nameof(MpPowerLoginCommand.UserName)] = ["Incorrect user id."];

        if (password.Length == 0) errors[nameof(MpPowerLoginCommand.Password)] = ["Password is required."];
        else if (password.Length > MaxPasswordLength) errors[nameof(MpPowerLoginCommand.Password)] = ["Incorrect password."];

        if (companyCode.Length == 0) errors[nameof(MpPowerLoginCommand.CompanyCode)] = ["Please select a company."];

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }

    private static string NewCode() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

    private static bool IsCodeFormat(string code) => code.Length == OtpLength && code.All(char.IsAsciiDigit);

    private static string HashCode(string challengeId, string code) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{challengeId}:{code}")));

    private static bool FixedEquals(string left, string right) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(left), Encoding.UTF8.GetBytes(right));
}
