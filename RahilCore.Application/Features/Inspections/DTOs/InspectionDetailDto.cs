using RahilCore.Application.Common.DTOs;

namespace RahilCore.Application.Features.Inspections.DTOs
{
    public class InspectionDetailDto
    {
        public long InspectionId { get; set; }
        public string InspectionNo { get; set; } = string.Empty;

        public long OrderId { get; set; }
        public string OrderNo { get; set; } = string.Empty;

        public long StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;

        public string? PicName { get; set; }
        public string? PicPhone { get; set; }

        public long InspectionFormId { get; set; }
        public string InspectionFormName { get; set; } = string.Empty;
        public DateTime ScheduleAt { get; set; }
        public DateTimeOffset? SubmittedAt { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? CreatedNote { get; set; }

        public DateTime LastActivityAt { get; set; }
        public string? LastActivityBy { get; set; }
        public string? LastActivityNote { get; set; }

        public BaseCustomerDto? Customer { get; set; }

        public BaseAssignmentDto? Assignment { get; set; }

        public InspectionVehicleDto? Vehicle { get; set; }

        public InspectionScoreDto? Score { get; set; }

        public InspectionSendReport? SendReport { get; set; }

        public FileAccessDto? Report { get; set; }

        public FileAccessDto? Certificate { get; set; }

        public IReadOnlyList<InspectionHistoryDto> Histories { get; set; } = [];
    }

    public sealed class InspectionSendReport
    {
        public bool IsSent { get; set; }

        public DateTime? SentAt { get; set; }

        public string? SentBy { get; set; }

        public string? RecipientEmail { get; set; }
        public string? ResendRecipientEmail { get; set; }
    }

    public sealed class InspectionHistoryDto
    {
        public long Id { get; set; }
        public string? FromStatus { get; set; }
        public string? ToStatus { get; set; }
        public string? ActionBy { get; set; }
        public DateTime? ActionAt { get; set; }
        public string? ActionNote { get; set; }
    }

    public sealed class InspectionScoreDto
    {
        public string? CurrentGrade { get; set; }

        public DateTime? ScoredAt { get; set; }
        public string? ScoredBy { get; set; }
        public string? ScoredNote { get; set; }

        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApprovalNote { get; set; }
    }

    public sealed class InspectionVehicleDto : BaseVehicleDto
    {
        public long? BrandId { get; set; }
        public long? ModelId { get; set; }
        public long? VariantId { get; set; }
        public long? ExteriorColorId { get; set; }
        public long? BodyTypeId { get; set; }
        public long? InteriorColorId { get; set; }
        public long? InteriorMaterialId { get; set; }
        public long? FuelTypeId { get; set; }
        public long? TransmissionId { get; set; }
        public long? OwnershipTypeId { get; set; }
    }
}
