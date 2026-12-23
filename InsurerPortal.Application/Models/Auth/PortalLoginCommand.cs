namespace InsurerPortal.Application.Models.Auth;

public sealed record PortalLoginCommand(string UserName, string Password);
