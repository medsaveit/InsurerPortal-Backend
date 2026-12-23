using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Interfaces.Auth;

public interface IOtpChallengeStore
{
    void Save(string challengeId, OtpChallengeState state);

    OtpChallengeState? Get(string challengeId);

    void Remove(string challengeId);
}
