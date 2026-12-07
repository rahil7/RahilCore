namespace RahilCore.Application.Features.Mobile.Inspections.Response
{
    public sealed class SubmitInspectionResponse
    {
        public long InspectionId { get; set; }

        public Guid ClientSubmissionId { get; set; }

        public string Status { get; set; } = "AWAITING_PHOTO";

        public List<SubmitInspectionFileResponseDto> Files { get; set; } = [];
    }

    public class SubmitInspectionFileResponseDto
    {
        public Guid LocalFileId { get; set; }

        public long ServerFileId { get; set; }

        public string FileCategory { get; set; } = string.Empty;

        public string UploadStatus { get; set; } = "PENDING";
    }
}
