using RahilCore.Domain.Entities.Common;

namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionScoringEn : BaseAuditCreatedEntity
    {
        public long InspectionId { get; set; }
        public int ScoringNo { get; set; }
        public long StatusId { get; set; }
        public decimal? Score { get; set; }
        public string? Grade { get; set; }
        public string? InteriorGrade { get; set; }
        public string? ExteriorGrade { get; set; }
        public string? EngineGrade { get; set; }
        public DateTime? ScoredAt { get; set; }
        public string? ScoredBy { get; set; }
        public string? ScoredNote  { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApprovalNote { get; set; }
    }
}
