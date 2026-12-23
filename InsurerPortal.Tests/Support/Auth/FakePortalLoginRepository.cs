using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Support.Auth;

public sealed class FakePortalLoginRepository : IPortalLoginRepository
{
    public const string Password = "Pass@123";
    public const string InsurerUser = "ins01";
    public const string AgentUser = "agent01";
    public const string NotAuthorisedUser = "blocked01";
    public const string FirstTimeUser = "newuser01";

    private static readonly Dictionary<string, PortalUserRecord> Users = new(StringComparer.OrdinalIgnoreCase)
    {
        [InsurerUser] = new("INS01", "INSHO", "NIA", "1", "BR01", true, false),
        [AgentUser] = new("AGENT01", "INSAG", "NIA", "1", "BR02", true, false),
        [NotAuthorisedUser] = new("BLOCKED01", "INSHO", "NIA", "1", "BR01", false, false),
        [FirstTimeUser] = new("NEWUSER01", "INSBO", "NIA", "2", "BR03", true, true),
    };

    public Task<PortalUserRecord?> FindUserAsync(string userName, string password, CancellationToken cancellationToken = default)
    {
        var found = password == Password && Users.TryGetValue(userName, out var user) ? user : null;
        return Task.FromResult(found);
    }
}
