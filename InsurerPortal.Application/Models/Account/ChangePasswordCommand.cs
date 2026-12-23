namespace InsurerPortal.Application.Models.Account;

public sealed record ChangePasswordCommand(string CurrentPassword, string NewPassword, string ConfirmPassword);
