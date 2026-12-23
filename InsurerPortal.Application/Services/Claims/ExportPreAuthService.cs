using InsurerPortal.Application.Interfaces.Claims;
using InsurerPortal.Application.Models.Claims;

namespace InsurerPortal.Application.Services.Claims;

/// <summary>
/// Orchestrates Pre-Auth Status search-to-Excel export.
/// Reuses the search service's validation and filtering logic, then passes results to the exporter.
/// </summary>
public sealed class ExportPreAuthService(SearchPreAuthService searchService, IPreAuthExcelExporter excelExporter)
{
    public async Task<byte[]> ExecuteAsync(PreAuthSearchQuery query, CancellationToken cancellationToken = default)
    {
        var records = await searchService.ExecuteAsync(query, cancellationToken);
        return excelExporter.Export(records);
    }
}
