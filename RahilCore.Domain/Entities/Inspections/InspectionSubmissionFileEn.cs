namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionSubmissionFileEn
    {
        public long Id { get; set; }
        public long InspectionId { get; set; }
        public Guid LocalFileId { get; set; }
        public string FileCategory { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public long FileSize { get; set; }
        public string? ObjectKey { get; set; }
        public string UploadStatus { get; set; } = "PENDING";
        public DateTime? UploadedAt { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string CreatedBy { get; set; } = null!;
    }
}
