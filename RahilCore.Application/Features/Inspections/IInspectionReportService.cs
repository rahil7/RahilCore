namespace RahilCore.Application.Features.Inspections
{
    public interface IInspectionReportService
    {
        Task<byte[]> GenerateAsync(long inspectionId,CancellationToken ct = default);
    }
}
