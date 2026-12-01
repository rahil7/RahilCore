using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Mobile.Inspections.Request
{
    public sealed class InspectionSubmitRequest
    {
        [Required]
        public DateTime StartedAt { get; set; }   // Waktu inspector mulai inspeksi (klik Start)
        
        [Required]
        public DateTime SubmittedAt { get; set; } // Waktu inspector submit inspeksi (klik Submit)

        [Required]
        public string PlateNo { get; set; } = string.Empty;

        [Required]
        public int YearOfManufacture { get; set; }

        [Required]
        public string Vin { get; set; } = string.Empty;

        [Required]
        public string EngineNo { get; set; } = string.Empty;

        [Required]
        public DateOnly TaxExpiryDate { get; set; }

        [Required]
        public decimal Odometer { get; set; }

        [Required]
        public decimal EngineCapacity { get; set; }

        [Required]
        public long BrandId { get; set; }

        [Required]
        public long ModelId { get; set; }

        [Required]
        public long VariantId { get; set; }

        [Required]
        public long BodyTypeId { get; set; }

        [Required]
        public long ExteriorColorId { get; set; }

        [Required]
        public long InteriorColorId { get; set; }

        [Required]
        public long InteriorMaterialId { get; set; }

        [Required]
        public long FuelTypeId { get; set; }

        [Required]
        public long TransmissionId { get; set; }

        [Required]
        public long OwnershipTypeId { get; set; }

        [Required]
        public bool FirstOwnership { get; set; }

        [Required]
        public bool IsOptimal { get; set; }

        [Required]
        public bool IsTestDrive { get; set; }

        [Required]
        public bool? IsRepaint { get; set; }

        [Required]
        public IFormFile? Signature { get; set; }

        [Required]
        public IReadOnlyList<InspectionSubmitItemRequest> Items { get; set; } = [];

        [Required]
        public IReadOnlyList<InspectionSubmitDamageItemRequest> DamageItems { get; set; } = [];
    }

    public sealed class InspectionSubmitItemRequest
    {
        [Required]
        public string Value { get; set; } = string.Empty;
        public string? Note { get; set; }
    }

    public sealed class InspectionSubmitDamageItemRequest
    {
        [Required]
        public long NoteId { get; set; }
        public string? Note { get; set; }
    }
}
