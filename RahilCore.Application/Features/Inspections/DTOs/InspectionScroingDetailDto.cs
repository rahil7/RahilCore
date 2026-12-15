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

        public DateTime? StartedAt { get; set; }   // Waktu inspector mulai inspeksi (klik Start)
        public DateTime? SubmittedAt { get; set; } // Waktu inspector submit inspeksi (klik Submit)
        public DateTime? ReceivedAt { get; set; }   // Waktu server menerima data
        public string? SubmittedBy { get; set; }

        public decimal? CurrentScore { get; set; }
        public string? CurrentGrade { get; set; }

        public DateTime? ScoredAt { get; set; }
        public string? ScoredBy { get; set; }
        public string? ScoredNote { get; set; }

        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApprovedNote { get; set; }

        public BaseVehicleDto? Vehicle { get; set; }
    }
}
