using InsurerPortal.Application.Services.Account;
using InsurerPortal.Application.Services.Auth;
using InsurerPortal.Application.Services.Claims;
using InsurerPortal.Application.Services.ClaimMis;
using Microsoft.Extensions.DependencyInjection;

namespace InsurerPortal.Application;

public static class ApplicationServices
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<LicHoLoginService>();
        services.AddScoped<PortalLoginService>();
        services.AddScoped<LicCustomerLoginService>();
        services.AddScoped<ChangePasswordService>();
        services.AddScoped<MpPowerLoginService>();
        services.AddScoped<LogoutService>();
        services.AddScoped<GetClaimsOfficeFiltersService>();
        services.AddScoped<GetClaimsBranchOfficesService>();
        services.AddScoped<SearchPreAuthService>();
        services.AddScoped<ExportPreAuthService>();
        services.AddScoped<SearchClaimMisService>();
        return services;
    }
}
