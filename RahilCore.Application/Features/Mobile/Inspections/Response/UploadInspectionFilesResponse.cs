namespace RahilCore.Application.Features.Mobile.Inspections.Response
{
    public sealed class UploadInspectionFilesResponse
    {
        public int TotalFiles { get; set; }

        public int SuccessCount { get; set; }

        public int FailedCount { get; set; }

        public List<UploadInspectionFileResultDto> Files { get; set; } = [];
    }

    public sealed class UploadInspectionFileResultDto
    {
        public long ServerFileId { get; set; }

        public string UploadStatus { get; set; } = string.Empty;

        public string? Message { get; set; }
    }
}
