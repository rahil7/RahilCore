using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Mobile.Inspections.Request
{
    public sealed class InspectionSubmitRequest
    {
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
    }
}
