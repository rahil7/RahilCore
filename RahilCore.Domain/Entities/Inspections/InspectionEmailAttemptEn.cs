namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionEmailAttemptEn
    {
        public long Id { get; set; }

        public long EmailLogId { get; set; }
        public int CycleNo { get; set; }
        public int AttemptNo { get; set; }

        public string RecipientEmail { get; set; } = null!;
        public List<string> CcEmails { get; set; } = [];
        public List<string> BccEmails { get; set; } = [];

        public string Status { get; set; } = "SENDING";

        public string? ErrorMessage { get; set; }
        public string? ProviderMessageId { get; set; }

        public DateTime AttemptedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public InspectionEmailLogEn? EmailLog { get; set; }
    }
}
