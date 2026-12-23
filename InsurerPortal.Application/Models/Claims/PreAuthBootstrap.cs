namespace InsurerPortal.Application.Models.Claims;

public sealed record PreAuthBootstrap(PreAuthProfile Profile, IReadOnlyList<CompanyOption> Companies);
