namespace InsurerPortal.Domain.Users;

public static class UserGroupCodes
{
    public const string BranchOffice = "INSBO";
    public const string RegionalOffice = "INSRO";
    public const string DivisionalOffice = "INSDO";
    public const string HeadOffice = "INSHO";
    public const string Agent = "INSAG";

    public static UserGroup FromCode(string? code) => code?.Trim().ToUpperInvariant() switch
    {
        BranchOffice => UserGroup.BranchOffice,
        RegionalOffice => UserGroup.RegionalOffice,
        DivisionalOffice => UserGroup.DivisionalOffice,
        HeadOffice => UserGroup.HeadOffice,
        Agent => UserGroup.Agent,
        _ => UserGroup.Unknown
    };

    public static string ToCode(this UserGroup group) => group switch
    {
        UserGroup.BranchOffice => BranchOffice,
        UserGroup.RegionalOffice => RegionalOffice,
        UserGroup.DivisionalOffice => DivisionalOffice,
        UserGroup.HeadOffice => HeadOffice,
        UserGroup.Agent => Agent,
        _ => string.Empty
    };
}
