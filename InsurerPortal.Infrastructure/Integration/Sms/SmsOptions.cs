namespace InsurerPortal.Infrastructure.Integration.Sms;

public sealed class SmsOptions
{
    public const string SectionName = "Sms";

    public string BaseUrl { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string SenderId { get; set; } = string.Empty;

    public string EntityId { get; set; } = string.Empty;

    public string OtpContentId { get; set; } = string.Empty;
}
