namespace RahilCore.Application.Features.Inspections.Reports
{
    public sealed class PreviewDocumentDto
    {
        public string Type { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string PreviewUrl { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
    }
}
