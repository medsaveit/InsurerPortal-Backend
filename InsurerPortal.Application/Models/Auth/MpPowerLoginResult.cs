namespace InsurerPortal.Application.Models.Auth;

public sealed record MpPowerLoginResult(
    bool OtpRequired,
    string? ChallengeId,
    string? MaskedMobile,
    AuthenticatedUser? User,
    AccessToken? Token,
    bool PasswordChangeRequired)
{
    public static MpPowerLoginResult SignedIn(AuthenticatedUser user, AccessToken token, bool passwordChangeRequired) =>
        new(false, null, null, user, token, passwordChangeRequired);

    public static MpPowerLoginResult OtpSent(string challengeId, string maskedMobile) =>
        new(true, challengeId, maskedMobile, null, null, false);
}
