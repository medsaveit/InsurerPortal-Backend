using InsurerPortal.Application.Interfaces.Auth;
using Microsoft.Extensions.Caching.Memory;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Infrastructure.Security.Auth;

public sealed class OtpChallengeStore(IMemoryCache cache) : IOtpChallengeStore
{
    private const string KeyPrefix = "mppower-otp:";

    public void Save(string challengeId, OtpChallengeState state) =>
        cache.Set(
            KeyPrefix + challengeId,
            state,
            new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = new DateTimeOffset(DateTime.SpecifyKind(state.ExpiresAtUtc, DateTimeKind.Utc)),
            });

    public OtpChallengeState? Get(string challengeId) =>
        cache.TryGetValue(KeyPrefix + challengeId, out OtpChallengeState? state) ? state : null;

    public void Remove(string challengeId) => cache.Remove(KeyPrefix + challengeId);
}
