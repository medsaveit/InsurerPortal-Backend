namespace InsurerPortal.Application.Dtos.Auth;

public sealed record MpPowerOtpVerifyRequest(string ChallengeId, string Code);
