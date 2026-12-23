using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Support.MpPower;

public sealed class FakeMpPowerLoginRepository : IMpPowerLoginRepository
{
    public const string Password = "Pass@123";
    public const string Company = "1000002825001";

    public const string NewUser = "mp01";
    public const string RegisteredUser = "mp02";
    public const string AgentGroupUser = "mp03";
    public const string NotAuthorisedUser = "mp04";
    public const string BadMobileUser = "mp05";
    public const string MobileOnFile = "9876543210";

    private static readonly Dictionary<string, PortalUserRecord> Users = new(StringComparer.OrdinalIgnoreCase)
    {
        [NewUser] = new("MP01", "INSHO", "NIA", "1", "BR01", true, false, MobileOnFile),
        [RegisteredUser] = new("MP02", "INSHO", "NIA", "1", "BR01", true, false, MobileOnFile),
        [AgentGroupUser] = new("MP03", "INSAG", "NIA", "1", "BR01", true, false, MobileOnFile),
        [NotAuthorisedUser] = new("MP04", "INSHO", "NIA", "1", "BR01", false, false, MobileOnFile),
        [BadMobileUser] = new("MP05", "INSHO", "NIA", "1", "BR01", true, false, "12345"),
    };

    public Task<PortalUserRecord?> FindUserAsync(string userName, string password, string companyCode, CancellationToken cancellationToken = default)
    {
        var found = password == Password && companyCode == Company && Users.TryGetValue(userName, out var user) ? user : null;
        return Task.FromResult(found);
    }
}
