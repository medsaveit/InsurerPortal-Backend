namespace InsurerPortal.Application.Models.Auth;

public sealed record OtpChallengeState(
    AuthenticatedUser User,
    bool PasswordChangeRequired,
    string Mobile,
    string CodeHash,
    DateTime ExpiresAtUtc,
    int FailedAttempts,
    int ResendCount);
