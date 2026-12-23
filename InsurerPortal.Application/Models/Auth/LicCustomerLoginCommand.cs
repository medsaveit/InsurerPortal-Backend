namespace InsurerPortal.Application.Models.Auth;

public sealed record LicCustomerLoginCommand(string PolicyNumber, string DateOfBirth);
