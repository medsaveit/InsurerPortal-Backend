using InsurerPortal.Application.Models;
using InsurerPortal.Application.Dtos.Account;
using InsurerPortal.Application.Services.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InsurerPortal.Application.Models.Account;

namespace InsurerPortal.Api.Controllers.Account;

[ApiController]
[Authorize]
[Route("api/v1/account")]
public sealed class AccountController(ChangePasswordService changePasswordService) : ControllerBase
{
    [HttpPost("change-password")]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        await changePasswordService.ChangeAsync(
            new ChangePasswordCommand(request.CurrentPassword, request.NewPassword, request.ConfirmPassword),
            cancellationToken);

        return Ok(ApiResponse<object>.Success(new { }, "Password changed successfully."));
    }
}
