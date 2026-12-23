using System.Net;
using System.Net.Http.Json;
using InsurerPortal.Application.Models;
using InsurerPortal.Application.Dtos.Auth;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Tests.Support.Auth;
using InsurerPortal.Tests.Support.MpPower;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Integration.MpPower;

public class MpPowerLoginEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string LoginUrl = "/api/v1/auth/mp-power/login";
    private const string VerifyUrl = "/api/v1/auth/mp-power/otp/verify";
    private const string ResendUrl = "/api/v1/auth/mp-power/otp/resend";

    private readonly HttpClient _client;
    private readonly FakeSmsSender _sms = new();

    public MpPowerLoginEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:MimsConnection", "Server=.;Database=Test;");
            builder.UseSetting("Jwt:Issuer", TestJwtSettings.Issuer);
            builder.UseSetting("Jwt:Audience", TestJwtSettings.Audience);
            builder.UseSetting("Jwt:SigningKey", TestJwtSettings.SigningKey);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IMpPowerLoginRepository>();
                services.AddSingleton<IMpPowerLoginRepository, FakeMpPowerLoginRepository>();
                services.RemoveAll<IMpPowerRegistrationRepository>();
                services.AddSingleton<IMpPowerRegistrationRepository, FakeMpPowerRegistrationRepository>();
                services.RemoveAll<ISmsSender>();
                services.AddSingleton(_sms);
                services.AddSingleton<ISmsSender>(sp => sp.GetRequiredService<FakeSmsSender>());
            });
        }).CreateClient();
    }

    private static MpPowerLoginRequest Request(string user) =>
        new(user, FakeMpPowerLoginRepository.Password, FakeMpPowerLoginRepository.Company);

    [Fact]
    public async Task Registered_user_gets_a_token_directly()
    {
        var response = await _client.PostAsJsonAsync(LoginUrl, Request(FakeMpPowerLoginRepository.RegisteredUser));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<MpPowerLoginResponse>>();
        Assert.False(body?.Data.OtpRequired);
        Assert.False(string.IsNullOrWhiteSpace(body?.Data.AccessToken));
    }

    [Fact]
    public async Task New_user_gets_an_otp_challenge_with_masked_mobile()
    {
        var response = await _client.PostAsJsonAsync(LoginUrl, Request(FakeMpPowerLoginRepository.NewUser));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<MpPowerLoginResponse>>();
        Assert.True(body?.Data.OtpRequired);
        Assert.False(string.IsNullOrWhiteSpace(body?.Data.ChallengeId));
        Assert.Equal("****210", body?.Data.MaskedMobile);
        Assert.Null(body?.Data.AccessToken);
    }

    [Fact]
    public async Task Wrong_otp_returns_400_and_correct_otp_returns_a_token()
    {
        var challenge = await ChallengeAsync(FakeMpPowerLoginRepository.NewUser);
        var wrong = _sms.LastCode == "000000" ? "111111" : "000000";

        var wrongResponse = await _client.PostAsJsonAsync(VerifyUrl, new MpPowerOtpVerifyRequest(challenge, wrong));
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse.StatusCode);

        var okResponse = await _client.PostAsJsonAsync(VerifyUrl, new MpPowerOtpVerifyRequest(challenge, _sms.LastCode!));
        Assert.Equal(HttpStatusCode.OK, okResponse.StatusCode);
        var body = await okResponse.Content.ReadFromJsonAsync<ApiResponse<MpPowerLoginResponse>>();
        Assert.False(string.IsNullOrWhiteSpace(body?.Data.AccessToken));
    }

    [Fact]
    public async Task Resend_returns_a_new_challenge_state_with_200()
    {
        var challenge = await ChallengeAsync(FakeMpPowerLoginRepository.NewUser);

        var response = await _client.PostAsJsonAsync(ResendUrl, new MpPowerOtpResendRequest(challenge));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_challenge_returns_401()
    {
        var response = await _client.PostAsJsonAsync(VerifyUrl, new MpPowerOtpVerifyRequest("does-not-exist", "123456"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Agent_group_on_mp_power_returns_403()
    {
        var response = await _client.PostAsJsonAsync(LoginUrl, Request(FakeMpPowerLoginRepository.AgentGroupUser));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Gateway_failure_returns_503()
    {
        _sms.FailNext = true;

        var response = await _client.PostAsJsonAsync(LoginUrl, Request(FakeMpPowerLoginRepository.NewUser));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    private async Task<string> ChallengeAsync(string user)
    {
        var response = await _client.PostAsJsonAsync(LoginUrl, Request(user));
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<MpPowerLoginResponse>>();
        return body!.Data.ChallengeId!;
    }
}
