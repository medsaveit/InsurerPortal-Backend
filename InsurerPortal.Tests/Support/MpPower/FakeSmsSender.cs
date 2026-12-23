using InsurerPortal.Application.Interfaces.Auth;

namespace InsurerPortal.Tests.Support.MpPower;

public sealed class FakeSmsSender : ISmsSender
{
    public string? LastMobile { get; private set; }
    public string? LastCode { get; private set; }
    public int SendCount { get; private set; }
    public bool FailNext { get; set; }

    public Task<bool> SendOtpAsync(string mobile, string code, CancellationToken cancellationToken = default)
    {
        SendCount++;
        LastMobile = mobile;
        LastCode = code;

        var sent = !FailNext;
        FailNext = false;
        return Task.FromResult(sent);
    }
}
