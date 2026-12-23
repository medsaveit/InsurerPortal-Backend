using InsurerPortal.Application.Models.Auth;
namespace InsurerPortal.Application.Dtos.Auth;

public sealed record MpPowerLoginResponse(
    bool OtpRequired,
    string? ChallengeId,
    string? MaskedMobile,
    string? AccessToken,
    DateTime? ExpiresAtUtc,
    string? UserName,
    string? Portal,
    string? Group,
    bool PasswordChangeRequired);
