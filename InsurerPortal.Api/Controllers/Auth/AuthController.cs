using InsurerPortal.Application.Models;
using InsurerPortal.Application.Dtos.Auth;
using InsurerPortal.Application.Services.Auth;
using InsurerPortal.Domain.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Api.Controllers.Auth;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    LicHoLoginService licHoLoginService,
    LicCustomerLoginService licCustomerLoginService,
    PortalLoginService portalLoginService,
    MpPowerLoginService mpPowerLoginService,
    LogoutService logoutService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("lic-customer/login")]
    public async Task<ActionResult<ApiResponse<LicCustomerLoginResponse>>> LicCustomerLogin(
        [FromBody] LicCustomerLoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await licCustomerLoginService.LoginAsync(
            new LicCustomerLoginCommand(request.PolicyNumber, request.DateOfBirth),
            cancellationToken);

        var data = new LicCustomerLoginResponse(
            result.Token.Value,
            result.Token.ExpiresAtUtc,
            result.User.PolicyNumber,
            result.CoveredPersonName,
            result.User.Portal);

        return Ok(ApiResponse<LicCustomerLoginResponse>.Success(data, "Login successful."));
    }

    [AllowAnonymous]
    [HttpPost("insurer/login")]
    public Task<ActionResult<ApiResponse<PortalLoginResponse>>> InsurerLogin(
        [FromBody] PortalLoginRequest request,
        CancellationToken cancellationToken) =>
        PortalLogin(PortalType.Insurer, request, cancellationToken);

    [AllowAnonymous]
    [HttpPost("agent/login")]
    public Task<ActionResult<ApiResponse<PortalLoginResponse>>> AgentLogin(
        [FromBody] PortalLoginRequest request,
        CancellationToken cancellationToken) =>
        PortalLogin(PortalType.Agent, request, cancellationToken);

    [AllowAnonymous]
    [HttpPost("lic-ho/login")]
    public async Task<ActionResult<ApiResponse<LicHoLoginResponse>>> LicHoLogin(
        [FromBody] LicHoLoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await licHoLoginService.LoginAsync(
            new LicHoLoginCommand(request.UserName, request.Password),
            cancellationToken);

        var data = new LicHoLoginResponse(
            result.Token.Value,
            result.Token.ExpiresAtUtc,
            result.User.UserName,
            result.User.Portal);

        return Ok(ApiResponse<LicHoLoginResponse>.Success(data, "Login successful."));
    }

    private async Task<ActionResult<ApiResponse<PortalLoginResponse>>> PortalLogin(
        PortalType portal,
        PortalLoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await portalLoginService.LoginAsync(
            portal,
            new PortalLoginCommand(request.UserName, request.Password),
            cancellationToken);

        var data = new PortalLoginResponse(
            result.Token.Value,
            result.Token.ExpiresAtUtc,
            result.User.UserName,
            result.User.Portal,
            result.User.GroupLogin,
            result.PasswordChangeRequired);

        return Ok(ApiResponse<PortalLoginResponse>.Success(data, "Login successful."));
    }
    [AllowAnonymous]
    [HttpPost("mp-power/login")]
    public async Task<ActionResult<ApiResponse<MpPowerLoginResponse>>> MpPowerLogin(
        [FromBody] MpPowerLoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mpPowerLoginService.LoginAsync(
            new MpPowerLoginCommand(request.UserName, request.Password, request.CompanyCode),
            cancellationToken);

        return Ok(ApiResponse<MpPowerLoginResponse>.Success(ToMpPowerResponse(result), result.OtpRequired ? "OTP sent." : "Login successful."));
    }

    [AllowAnonymous]
    [HttpPost("mp-power/otp/verify")]
    public ActionResult<ApiResponse<MpPowerLoginResponse>> MpPowerVerifyOtp([FromBody] MpPowerOtpVerifyRequest request)
    {
        var result = mpPowerLoginService.VerifyOtp(request.ChallengeId, request.Code);
        return Ok(ApiResponse<MpPowerLoginResponse>.Success(ToMpPowerResponse(result), "Login successful."));
    }

    [AllowAnonymous]
    [HttpPost("mp-power/otp/resend")]
    public async Task<ActionResult<ApiResponse<MpPowerLoginResponse>>> MpPowerResendOtp(
        [FromBody] MpPowerOtpResendRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mpPowerLoginService.ResendOtpAsync(request.ChallengeId, cancellationToken);
        return Ok(ApiResponse<MpPowerLoginResponse>.Success(ToMpPowerResponse(result), "OTP sent again."));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<object>>> Logout(CancellationToken cancellationToken)
    {
        await logoutService.ExecuteAsync(new LogoutCommand(), cancellationToken);
        return Ok(ApiResponse<object>.Success(new { }, "Logged out successfully."));
    }

    private static MpPowerLoginResponse ToMpPowerResponse(MpPowerLoginResult result) =>
        result.OtpRequired
            ? new MpPowerLoginResponse(true, result.ChallengeId, result.MaskedMobile, null, null, null, null, null, false)
            : new MpPowerLoginResponse(
                false,
                null,
                null,
                result.Token!.Value,
                result.Token.ExpiresAtUtc,
                result.User!.UserName,
                result.User.Portal,
                result.User.GroupLogin,
                result.PasswordChangeRequired);
}
