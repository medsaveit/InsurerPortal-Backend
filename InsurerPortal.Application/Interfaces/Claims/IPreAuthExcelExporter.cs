using InsurerPortal.Application.Models.Claims;

namespace InsurerPortal.Application.Interfaces.Claims;

public interface IPreAuthExcelExporter
{
    byte[] Export(IReadOnlyList<PreAuthRecord> records);
}
