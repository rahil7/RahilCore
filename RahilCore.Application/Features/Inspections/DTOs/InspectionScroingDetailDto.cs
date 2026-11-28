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

        public IReadOnlyList<InspectionScoringGroupDto>? InspectionGroup { set; get; }
    }

    public sealed class InspectionScoringGroupDto : BaseInspectionFormDto
    {
        public IReadOnlyList<InspectionScoringSectionDto> Sections { get; set; } = [];
    }

    public sealed class InspectionScoringSectionDto : BaseInspectionFormDto
    {
        public IReadOnlyList<InspectionScoringSubsectionDto> Subsections { get; set; } = [];
    }

    public sealed class InspectionScoringSubsectionDto : BaseInspectionFormDto
    {
        public IReadOnlyList<InspectionItemDto> Items { get; set; } = [];
    }

    public sealed class InspectionItemDto : BaseInspectionFormDto
    {
        public string InputType { get; set; } = null!;
        public IReadOnlyList<InspectionItemOptionDto> Options { get; set; } = [];
        public bool IsRequired { get; set; }
        public bool HaveNote { get; set; }
        public bool HavePhoto { get; set; }
        public bool IsRequiredPhoto { get; set; }
        public bool IsDamaged { get; set; }
        public string? Value { get; set; }
        public string? Note { get; set; }
        public List<InspectionScoringPhotoDto>? Photos { get; set; }
    }

    public sealed class InspectionScoringPhotoDto
    {
        public long Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string? ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
    }
}
