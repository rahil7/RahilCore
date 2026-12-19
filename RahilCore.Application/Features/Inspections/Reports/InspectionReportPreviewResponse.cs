namespace RahilCore.Application.Features.Inspections.Reports
{
    public sealed class InspectionReportPreviewResponse
    {
        public long InspectionId { get; set; }
        public string InspectionNo { get; set; } = string.Empty;
        public DateTime? GeneratedAt { get; set; }
        public IReadOnlyList<PreviewDocumentDto> Documents { get; set; } = [];
    }

    public sealed class PreviewDocumentDto
    {
        public string Type { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string PreviewUrl { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
    }
}
