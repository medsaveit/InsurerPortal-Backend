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

public class LicCustomerLoginEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Url = "/api/v1/auth/lic-customer/login";
    private readonly HttpClient _client;

    public LicCustomerLoginEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:MimsConnection", "Server=.;Database=Test;");
            builder.UseSetting("Jwt:Issuer", TestJwtSettings.Issuer);
            builder.UseSetting("Jwt:Audience", TestJwtSettings.Audience);
            builder.UseSetting("Jwt:SigningKey", TestJwtSettings.SigningKey);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ILicCustomerLoginRepository>();
                services.AddSingleton<ILicCustomerLoginRepository, FakeLicCustomerLoginRepository>();
            });
        }).CreateClient();
    }

    [Fact]
    public async Task Valid_credentials_return_token_and_covered_person_in_success_envelope()
    {
        var response = await _client.PostAsJsonAsync(Url,
            new LicCustomerLoginRequest(FakeLicCustomerLoginRepository.PolicyNumber, FakeLicCustomerLoginRepository.DateOfBirth));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<LicCustomerLoginResponse>>();
        Assert.Equal("success", body?.Status);
        Assert.False(string.IsNullOrWhiteSpace(body?.Data.AccessToken));
        Assert.Equal(FakeLicCustomerLoginRepository.CoveredPerson, body?.Data.CoveredPersonName);
        Assert.Equal(FakeLicCustomerLoginRepository.PolicyNumber, body?.Data.PolicyNumber);
    }

    [Fact]
    public async Task Wrong_birth_date_returns_401()
    {
        var response = await _client.PostAsJsonAsync(Url,
            new LicCustomerLoginRequest(FakeLicCustomerLoginRepository.PolicyNumber, "01011990"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Badly_formatted_birth_date_returns_400()
    {
        var response = await _client.PostAsJsonAsync(Url,
            new LicCustomerLoginRequest(FakeLicCustomerLoginRepository.PolicyNumber, "1964-12-21"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
