namespace InsurerPortal.Application.Dtos.Account;

public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmPassword);
