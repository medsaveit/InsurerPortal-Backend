namespace InsurerPortal.Infrastructure.Common;

public static class StoredProcedures
{
    public static class Auth
    {
        public const string ValidateUser = "Usp_ValidateUserNew";
        public const string ValidateUserMpPower = "Usp_ValidateUserNewMPPower";
        public const string CheckFirstTimeUser = "usp_checkfirsttimeuser";
        public const string LicHoLogin = "usp_licLogin";
        public const string LicCustomerLogin = "sp_LoginCheckInsured";
    }

    public static class Account
    {
        public const string ChangePassword = "Usp_ChangePassword";
        public const string UpdateContactDetails = "usp_UpdateContactDetails";
        public const string UpdateInsurerContactDetails = "usp_UpdateInsurerContactDetails";
    }

    public static class Claims
    {
        public const string InsurerClaimStatus = "usp_InsurerClaimStatus";
        public const string AgentClaimStatus = "usp_AgentClaimStatus";
        public const string InsurerClaimAudit = "usp_InsurerClaimAudit";
        public const string GetInsurerClaimDetail = "Usp_getInsurerClaimDetail";
    }

    public static class Hospitals
    {
        public const string ProviderSearch = "Usp_ProviderSearch";
        public const string ProviderSearchMpPower = "Usp_ProviderSearchMPPower";
        public const string StateCity = "Usp_StateCity";
    }
}
