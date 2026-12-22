namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionEmailLogEn
    {
        public long Id { get; set; }
        public long InspectionId { get; set; }

        public string RecipientEmail { get; set; } = null!;

        public List<string> CcEmails { get; set; } = [];
        public List<string> BccEmails { get; set; } = [];

        public string Status { get; set; } = "READY";

        public int AttemptCount { get; set; }
        public int SentCount { get; set; }
        public int MaxAttempts { get; set; } = 5;
        public int CycleNo { get; set; } = 1;

        public DateTime? LastAttemptAt { get; set; }
        public DateTime? SentAt { get; set; }
        public string? SentBy { get; set; }
        public string? LastError { get; set; }

        public DateTime? ResetAt { get; set; }
        public string? ResetBy { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
