using System.Globalization;
using InsurerPortal.Application.Interfaces.Auth;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InsurerPortal.Infrastructure.Integration.Sms;

public sealed class SmsGatewaySender(HttpClient httpClient, IOptions<SmsOptions> options, ILogger<SmsGatewaySender> logger) : ISmsSender
{
    private const string OtpTemplate = "Welcome to MedSave Portal. OTP for Insured Registration is {0}";

    private const string SuccessMarker = "Message submitted successfully";

    public async Task<bool> SendOtpAsync(string mobile, string code, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        var message = string.Format(CultureInfo.InvariantCulture, OtpTemplate, code);

        var parameters = new (string Key, string Value)[]
        {
            ("username", settings.Username),
            ("password", settings.Password),
            ("messageType", "lang"),
            ("mobile", mobile),
            ("senderId", settings.SenderId),
            ("ContentID", settings.OtpContentId),
            ("EntityID", settings.EntityId),
            ("message", message),
        };

        var query = string.Join("&", parameters.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));

        using var response = await httpClient.GetAsync($"{settings.BaseUrl}?{query}", cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        var firstLine = body.Split('\r')[0];
        var sent = firstLine.Contains(SuccessMarker, StringComparison.Ordinal);
        if (!sent)
        {
            logger.LogWarning("SMS gateway did not accept the OTP message. HTTP status {StatusCode}.", (int)response.StatusCode);
        }

        return sent;
    }
}
