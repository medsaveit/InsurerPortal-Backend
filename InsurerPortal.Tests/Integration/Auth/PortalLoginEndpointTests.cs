using System.Net;
using System.Net.Http.Json;
using InsurerPortal.Application.Models;
using InsurerPortal.Application.Dtos.Auth;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Tests.Support.Auth;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Integration.Auth;

public class PortalLoginEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string InsurerUrl = "/api/v1/auth/insurer/login";
    private const string AgentUrl = "/api/v1/auth/agent/login";
    private readonly HttpClient _client;

    public PortalLoginEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:MimsConnection", "Server=.;Database=Test;");
            builder.UseSetting("Jwt:Issuer", TestJwtSettings.Issuer);
            builder.UseSetting("Jwt:Audience", TestJwtSettings.Audience);
            builder.UseSetting("Jwt:SigningKey", TestJwtSettings.SigningKey);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IPortalLoginRepository>();
                services.AddSingleton<IPortalLoginRepository, FakePortalLoginRepository>();
            });
        }).CreateClient();
    }

    [Fact]
    public async Task Insurer_login_returns_token_and_user_details_in_success_envelope()
    {
        var response = await _client.PostAsJsonAsync(InsurerUrl,
            new PortalLoginRequest(FakePortalLoginRepository.InsurerUser, FakePortalLoginRepository.Password));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<PortalLoginResponse>>();
        Assert.Equal("success", body?.Status);
        Assert.False(string.IsNullOrWhiteSpace(body?.Data.AccessToken));
        Assert.Equal("INS01", body?.Data.UserName);
        Assert.Equal("Insurer", body?.Data.Portal);
        Assert.Equal("INSHO", body?.Data.Group);
    }

    [Fact]
    public async Task Agent_login_succeeds_for_an_agent_user()
    {
        var response = await _client.PostAsJsonAsync(AgentUrl,
            new PortalLoginRequest(FakePortalLoginRepository.AgentUser, FakePortalLoginRepository.Password));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Wrong_password_returns_401()
    {
        var response = await _client.PostAsJsonAsync(InsurerUrl,
            new PortalLoginRequest(FakePortalLoginRepository.InsurerUser, "wrong"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Agent_user_on_the_insurer_endpoint_returns_403()
    {
        var response = await _client.PostAsJsonAsync(InsurerUrl,
            new PortalLoginRequest(FakePortalLoginRepository.AgentUser, FakePortalLoginRepository.Password));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Empty_fields_return_400()
    {
        var response = await _client.PostAsJsonAsync(InsurerUrl, new PortalLoginRequest("", ""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
