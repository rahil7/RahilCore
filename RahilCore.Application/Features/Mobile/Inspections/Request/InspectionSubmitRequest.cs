using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Mobile.Inspections.Request
{
    public sealed class InspectionSubmitRequest
    {
        // UUID yang dibuat Flutter dan disimpan secara lokal.
        // Digunakan untuk mencegah duplikasi ketika request di-retry.
        [Required]
        public Guid ClientSubmissionId { get; set; }

        [Required]
        public DateTimeOffset StartedAt { get; set; }

        [Required]
        public DateTimeOffset SubmittedAt { get; set; }

        [Required]
        public string PlateNo { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int YearOfManufacture { get; set; }

        [Required]
        public string Vin { get; set; } = string.Empty;

        [Required]
        public string EngineNo { get; set; } = string.Empty;

        [Required]
        public DateOnly TaxExpiryDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Odometer { get; set; }

        [Range(0, double.MaxValue)]
        public decimal EngineCapacity { get; set; }

        [Range(1, long.MaxValue)]
        public long BrandId { get; set; }

        [Range(1, long.MaxValue)]
        public long ModelId { get; set; }

        [Range(1, long.MaxValue)]
        public long VariantId { get; set; }

        [Range(1, long.MaxValue)]
        public long BodyTypeId { get; set; }

        [Range(1, long.MaxValue)]
        public long ExteriorColorId { get; set; }

        [Range(1, long.MaxValue)]
        public long InteriorColorId { get; set; }

        [Range(1, long.MaxValue)]
        public long InteriorMaterialId { get; set; }

        [Range(1, long.MaxValue)]
        public long FuelTypeId { get; set; }

        [Range(1, long.MaxValue)]
        public long TransmissionId { get; set; }

        [Range(1, long.MaxValue)]
        public long OwnershipTypeId { get; set; }

        public bool FirstOwnership { get; set; }

        public bool IsOptimal { get; set; }

        public bool IsTestDrive { get; set; }

        public bool IsRepaint { get; set; }

        public string? Note { get; set; }

        // File metadata, bukan path lokal.
        public InspectionSubmitFileRequest? VehiclePhoto { get; set; }

        [Required]
        public InspectionSubmitFileRequest Signature { get; set; } = new();

        [Required]
        public IReadOnlyList<InspectionSubmitItemRequest> Items { get; set; } = [];

        [Required]
        public IReadOnlyList<InspectionSubmitDamageItemRequest> DamageItems { get; set; } = [];
    }

    public sealed class InspectionSubmitItemRequest
    {
        [Range(1, long.MaxValue)]
        public long FormItemId { get; set; }

        [Required]
        public string Value { get; set; } = string.Empty;

        public string? Note { get; set; }

        public IReadOnlyList<InspectionSubmitFileRequest> Photos { get; set; } = [];
    }

    public sealed class InspectionSubmitDamageItemRequest
    {
        [Range(1, long.MaxValue)]
        public long FormItemId { get; set; }

        [Range(1, long.MaxValue)]
        public long NoteId { get; set; }

        public string? Note { get; set; }

        public IReadOnlyList<InspectionSubmitFileRequest> Photos { get; set; } = [];
    }

    public sealed class InspectionSubmitFileRequest
    {
        [Required]
        public Guid LocalFileId { get; set; }

        [Required]
        public string FileName { get; set; } = string.Empty;

        [Required]
        public string ContentType { get; set; } = string.Empty;

        [Range(1, long.MaxValue)]
        public long FileSize { get; set; }
    }
}
