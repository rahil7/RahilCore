using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Mobile.Inspections.Request
{
    public class InspectionSubmitRequest
    {
        // Idempotency key agar request retry tidak membuat submission duplikat.
        [Required]
        public Guid ClientSubmissionId { get; set; }

        [Required]
        public DateTimeOffset? StartedAt { get; set; }

        [Required]
        public DateTimeOffset? SubmittedAt { get; set; }

        // Vehicle details
        [Required]
        [MaxLength(20)]
        public string PlateNo { get; set; } = string.Empty;

        public int? YearOfManufacture { get; set; }

        [MaxLength(100)]
        public string? Vin { get; set; }

        [MaxLength(100)]
        public string? EngineNo { get; set; }

        public DateOnly? TaxExpiryDate { get; set; }

        public int? Odometer { get; set; }

        public int? EngineCapacity { get; set; }

        public long? BrandId { get; set; }

        public long? ModelId { get; set; }

        public long? VariantId { get; set; }

        public long? BodyTypeId { get; set; }

        public long? ExteriorColorId { get; set; }

        public long? InteriorColorId { get; set; }

        public long? InteriorMaterialId { get; set; }

        public long? FuelTypeId { get; set; }

        public long? TransmissionId { get; set; }

        public long? OwnershipTypeId { get; set; }

        public bool? FirstOwnership { get; set; }

        // Inspection requirements
        public bool IsOptimal { get; set; }

        public bool IsTestDrive { get; set; }

        public bool IsRepaint { get; set; }

        [MaxLength(2000)]
        public string? Note { get; set; }

        // Main files
        [Required]
        public InspectionFileDto Signature { get; set; } = new();

        public InspectionFileDto? VehiclePhoto { get; set; }

        // Inspection results
        public List<SubmitInspectionItemDto> Items { get; set; } = [];

        // Damage results
        public List<SubmitInspectionDamageItemDto> DamageItems { get; set; } = [];
    }

    public class SubmitInspectionItemDto
    {
        [Required]
        public long FormItemId { get; set; }

        [Required]
        public string Value { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Note { get; set; }

        public List<InspectionFileDto> Photos { get; set; } = [];
    }

    public class SubmitInspectionDamageItemDto
    {
        [Required]
        public long FormItemId { get; set; }

        [Required]
        [RegularExpression("^(INSPECTION_ITEM|MANUAL)$")]
        public string SourceType { get; set; } = string.Empty;

        // Nullable karena damage dari INSPECTION_ITEM tidak memiliki NoteId.
        public long? NoteId { get; set; }

        [MaxLength(2000)]
        public string? Note { get; set; }

        public List<InspectionFileDto> Photos { get; set; } = [];
    }

    public class InspectionFileDto
    {
        [Required]
        public Guid LocalFileId { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        [Range(1, long.MaxValue)]
        public long FileSize { get; set; }
    }
}
