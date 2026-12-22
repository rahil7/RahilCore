namespace RahilCore.Application.Features.Inspections.Reports
{
    public sealed class InspectionReportGenerateResponse
    {
        public long InspectionId { get; set; }
        public string InspectionNo { get; set; } = string.Empty;
        public DateTime? GeneratedAt { get; set; }
        public IReadOnlyList<PreviewDocumentDto> Documents { get; set; } = [];
    }
}
