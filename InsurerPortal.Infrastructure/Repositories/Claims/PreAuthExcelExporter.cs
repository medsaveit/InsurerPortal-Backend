using ClosedXML.Excel;
using InsurerPortal.Application.Interfaces.Claims;
using InsurerPortal.Application.Models.Claims;

namespace InsurerPortal.Infrastructure.Repositories.Claims;

public sealed class PreAuthExcelExporter : IPreAuthExcelExporter
{
    private static readonly string[] Headers =
    [
        "Sr. No.", "Intimation Date", "File No.", "Policy No.", "Status", "EMPCODE", "Card No.",
        "Patient Name", "Proposer Name", "Approved Amt", "Approved Date", "Admission Date",
        "Hospital Name", "Hospital Address", "Disease",
    ];

    public byte[] Export(IReadOnlyList<PreAuthRecord> records)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Pre-Auth Status");

        WriteHeaders(sheet);
        WriteRows(sheet, records);
        AdjustColumns(sheet);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void WriteHeaders(IXLWorksheet sheet)
    {
        for (var i = 0; i < Headers.Length; i++)
        {
            var cell = sheet.Cell(1, i + 1);
            cell.Value = Headers[i];
            cell.Style.Font.Bold = true;
        }
    }

    private static void WriteRows(IXLWorksheet sheet, IReadOnlyList<PreAuthRecord> records)
    {
        for (var index = 0; index < records.Count; index++)
        {
            var record = records[index];
            var row = index + 2;

            sheet.Cell(row, 1).Value = index + 1;
            sheet.Cell(row, 2).Value = record.IntimationDate;
            sheet.Cell(row, 3).Value = record.FileNo;
            sheet.Cell(row, 4).Value = record.PolicyNo;
            sheet.Cell(row, 5).Value = record.Status;
            sheet.Cell(row, 6).Value = record.EmpCode;
            sheet.Cell(row, 7).Value = record.CardNo;
            sheet.Cell(row, 8).Value = record.PatientName;
            sheet.Cell(row, 9).Value = record.ProposerName;
            sheet.Cell(row, 10).Value = record.ApprovedAmount;
            sheet.Cell(row, 11).Value = record.ApprovedDate;
            sheet.Cell(row, 12).Value = record.AdmissionDate;
            sheet.Cell(row, 13).Value = record.HospitalName;
            sheet.Cell(row, 14).Value = record.HospitalAddress;
            sheet.Cell(row, 15).Value = record.Disease;
        }
    }

    private static void AdjustColumns(IXLWorksheet sheet) =>
        sheet.Columns().AdjustToContents();
}
