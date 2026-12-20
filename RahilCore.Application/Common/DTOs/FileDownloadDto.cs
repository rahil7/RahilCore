namespace RahilCore.Application.Common.DTOs
{
    public sealed class FileDownloadDto
    {
        public required Stream Stream { get; init; }
        public required string FileName { get; init; }
        public required string ContentType { get; init; }
    }
}
