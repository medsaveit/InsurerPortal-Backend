using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using InsurerPortal.Application.Dtos.Account;
using InsurerPortal.Application.Interfaces.Account;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Tests.Support.Account;
using InsurerPortal.Tests.Support.Auth;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Integration.Account;

public class ChangePasswordEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Url = "/api/v1/account/change-password";
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ChangePasswordEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:MimsConnection", "Server=.;Database=Test;");
            builder.UseSetting("Jwt:Issuer", TestJwtSettings.Issuer);
            builder.UseSetting("Jwt:Audience", TestJwtSettings.Audience);
            builder.UseSetting("Jwt:SigningKey", TestJwtSettings.SigningKey);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IPasswordRepository>();
                services.AddSingleton<IPasswordRepository, FakePasswordRepository>();
            });
        });
        _client = _factory.CreateClient();
    }

    private void SignInAs(string portal)
    {
        var token = _factory.Services.GetRequiredService<IAccessTokenService>()
            .Create(new AuthenticatedUser("INS01", portal, string.Empty, "INSHO"));
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);
    }

    [Fact]
    public async Task Without_a_token_the_endpoint_returns_401()
    {
        var response = await _client.PostAsJsonAsync(Url,
            new ChangePasswordRequest(FakePasswordRepository.CurrentPassword, "New@456", "New@456"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Signed_in_insurer_can_change_the_password()
    {
        SignInAs("Insurer");

        var response = await _client.PostAsJsonAsync(Url,
            new ChangePasswordRequest(FakePasswordRepository.CurrentPassword, "New@456", "New@456"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Wrong_current_password_returns_400()
    {
        SignInAs("Insurer");

        var response = await _client.PostAsJsonAsync(Url, new ChangePasswordRequest("wrong", "New@456", "New@456"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Lic_portal_user_gets_403()
    {
        SignInAs("Lic");

        var response = await _client.PostAsJsonAsync(Url,
            new ChangePasswordRequest(FakePasswordRepository.CurrentPassword, "New@456", "New@456"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
