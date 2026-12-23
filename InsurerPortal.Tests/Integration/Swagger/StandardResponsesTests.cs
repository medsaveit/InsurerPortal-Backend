using System.Net;
using System.Text.Json;
using InsurerPortal.Tests.Support.Auth;
using Microsoft.AspNetCore.Mvc.Testing;

namespace InsurerPortal.Tests.Integration.Swagger;

public class StandardResponsesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public StandardResponsesTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:MimsConnection", "Server=.;Database=Test;");
            builder.UseSetting("Jwt:Issuer", TestJwtSettings.Issuer);
            builder.UseSetting("Jwt:Audience", TestJwtSettings.Audience);
            builder.UseSetting("Jwt:SigningKey", TestJwtSettings.SigningKey);
        }).CreateClient();
    }

    [Theory]
    [InlineData("/api/v1/auth/insurer/login", "post")]
    [InlineData("/api/v1/auth/mp-power/otp/verify", "post")]
    [InlineData("/api/v1/account/change-password", "post")]
    public async Task Every_endpoint_documents_the_standard_error_responses(string path, string method)
    {
        using var document = await SwaggerDocumentAsync();

        var responses = document.RootElement.GetProperty("paths").GetProperty(path).GetProperty(method).GetProperty("responses");

        foreach (var code in new[] { "200", "400", "401", "403", "500" })
        {
            Assert.True(responses.TryGetProperty(code, out _), $"{method} {path} is missing response {code}.");
        }
    }

    private async Task<JsonDocument> SwaggerDocumentAsync()
    {
        var response = await _client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }
}
