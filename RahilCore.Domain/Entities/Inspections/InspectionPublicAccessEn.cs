namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionPublicAccessEn
    {
        public long Id { get; set; }
        public long InspectionId { get; set; }

        public string TokenHash { get; set; } = null!;

        public DateTime? ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public DateTime? RevokedAt { get; set; }
        public string? RevokedBy { get; set; }

        public InspectionEn? Inspection { get; set; }

        public string Status { get; set; } = "PENDING";
    }
}
