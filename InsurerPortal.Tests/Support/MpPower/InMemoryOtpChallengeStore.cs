using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Support.MpPower;

public sealed class InMemoryOtpChallengeStore : IOtpChallengeStore
{
    private readonly Dictionary<string, OtpChallengeState> _items = new();

    public int Count => _items.Count;

    public void Save(string challengeId, OtpChallengeState state) => _items[challengeId] = state;

    public OtpChallengeState? Get(string challengeId) => _items.TryGetValue(challengeId, out var state) ? state : null;

    public void Remove(string challengeId) => _items.Remove(challengeId);
}
