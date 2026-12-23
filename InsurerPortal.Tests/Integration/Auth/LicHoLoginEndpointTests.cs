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

public class LicHoLoginEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string LoginUrl = "/api/v1/auth/lic-ho/login";
    private readonly HttpClient _client;

    public LicHoLoginEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:MimsConnection", "Server=.;Database=Test;");
            builder.UseSetting("Jwt:Issuer", TestJwtSettings.Issuer);
            builder.UseSetting("Jwt:Audience", TestJwtSettings.Audience);
            builder.UseSetting("Jwt:SigningKey", TestJwtSettings.SigningKey);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ILicHoLoginRepository>();
                services.AddSingleton<ILicHoLoginRepository, FakeLicHoLoginRepository>();
            });
        }).CreateClient();
    }

    [Fact]
    public async Task Valid_credentials_return_token_in_success_envelope()
    {
        var response = await _client.PostAsJsonAsync(LoginUrl,
            new LicHoLoginRequest(FakeLicHoLoginRepository.ValidUser, FakeLicHoLoginRepository.ValidPassword));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<LicHoLoginResponse>>();
        Assert.Equal("success", body?.Status);
        Assert.False(string.IsNullOrWhiteSpace(body?.Data.AccessToken));
        Assert.Equal("ravi", body?.Data.UserName);
        Assert.Equal("Lic", body?.Data.Portal);
    }

    [Fact]
    public async Task Wrong_password_returns_401_problem_details()
    {
        var response = await _client.PostAsJsonAsync(LoginUrl, new LicHoLoginRequest("ravi", "wrong"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Empty_fields_return_400()
    {
        var response = await _client.PostAsJsonAsync(LoginUrl, new LicHoLoginRequest("", ""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
