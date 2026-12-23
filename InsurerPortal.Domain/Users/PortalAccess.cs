namespace InsurerPortal.Domain.Users;

public static class PortalAccess
{
    private static readonly string[] OfficeGroups =
    [
        UserGroupCodes.BranchOffice,
        UserGroupCodes.RegionalOffice,
        UserGroupCodes.DivisionalOffice,
        UserGroupCodes.HeadOffice
    ];

    public static bool IsGroupAllowed(PortalType portal, string? groupCode)
    {
        var code = groupCode?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code))
        {
            return false;
        }

        return portal switch
        {
            PortalType.Insurer or PortalType.MpPower => OfficeGroups.Contains(code),
            PortalType.Agent => code == UserGroupCodes.Agent,
            _ => false
        };
    }
}
