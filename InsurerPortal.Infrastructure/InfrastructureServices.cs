using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Account;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Application.Interfaces.Claims;
using InsurerPortal.Application.Interfaces.ClaimMis;
using InsurerPortal.Infrastructure.Repositories.Account;
using InsurerPortal.Infrastructure.Repositories.Auth;
using InsurerPortal.Infrastructure.Repositories.Claims;
using InsurerPortal.Infrastructure.Repositories.ClaimMis;
using InsurerPortal.Infrastructure.Security.Auth;
using Microsoft.Extensions.Options;
using InsurerPortal.Infrastructure.Data;
using InsurerPortal.Infrastructure.Integration.Sms;
using InsurerPortal.Infrastructure.Clock;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InsurerPortal.Infrastructure;

public static class InfrastructureServices
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IStoredProcedureRunner, StoredProcedureRunner>();
        services.AddScoped<ILicHoLoginRepository, LicHoLoginRepository>();
        services.AddScoped<IPortalLoginRepository, PortalLoginRepository>();
        services.AddScoped<ILicCustomerLoginRepository, LicCustomerLoginRepository>();
        services.AddScoped<IPasswordRepository, PasswordRepository>();
        services.AddScoped<IMpPowerLoginRepository, MpPowerLoginRepository>();
        services.AddScoped<IMpPowerRegistrationRepository, MpPowerRegistrationRepository>();
        services.AddScoped<IPreAuthRepository, PreAuthRepository>();
        services.AddScoped<IPreAuthExcelExporter, PreAuthExcelExporter>();
        services.AddScoped<IClaimMisRepository, ClaimMisRepository>();
        services.AddSingleton<IOtpChallengeStore, OtpChallengeStore>();
        services.AddMemoryCache();

        services.AddOptions<SmsOptions>().Bind(configuration.GetSection(SmsOptions.SectionName));
        services.AddHttpClient<ISmsSender, SmsGatewaySender>();
        services.AddSingleton<ILegacyPasswordEncoder, LegacyPasswordEncoder>();
        services.AddSingleton<IAccessTokenService, JwtAccessTokenService>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();

        return services;
    }
}
