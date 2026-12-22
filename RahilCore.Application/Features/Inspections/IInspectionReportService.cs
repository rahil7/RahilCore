using RahilCore.Application.Features.Inspections.Reports;

namespace RahilCore.Application.Features.Inspections
{
    public interface IInspectionReportService
    {
        Task<InspectionReportGenerateResponse> ReportGenerate(long inspectionId, string username, CancellationToken ct = default);
        Task<byte[]> GenerateReportInspectionAsync(long inspectionId,CancellationToken ct = default);
        Task<byte[]> GenerateSertificateAsync(long inspectionId, CancellationToken ct = default);
    }
}
