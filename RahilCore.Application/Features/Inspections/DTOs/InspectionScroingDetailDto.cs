using RahilCore.Application.Common.DTOs;

namespace RahilCore.Application.Features.Inspections.DTOs
{
    public sealed class InspectionScroingDetailDto
    {
        public long InspectionId { get; set; }
        public string InspectionNo { get; set; } = string.Empty;

        public long OrderId { get; set; }
        public string OrderNo { get; set; } = string.Empty;

        public long StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;

        public bool IsOptimal { get; set; }
        public bool IsTestDrive { get; set; }
        public bool IsRepaint { get; set; }
        public string? InspectionNote { get; set; }

        public decimal? CurrentScore { get; set; }
        public string? CurrentGrade { get; set; }
        public string? InteriorGrade { get; set; }
        public string? ExteriorGrade { get; set; }
        public string? EngineGrade { get; set; }

        public DateTime? ScoredAt { get; set; }
        public string? ScoredBy { get; set; }
        public string? ScoredNote { get; set; }

        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApprovalNote { get; set; }
        public bool RptHasGenerate { get; set; }
        public string? ReportNote { get; set; }

        public bool CanRevision { get; set; }

        public BaseVehicleDto? Vehicle { get; set; }
    }
}
