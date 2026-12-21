using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Inspections.Request
{
    public sealed class VehicleUpdateRequest
    {
        public string? PlateNo { get; set; }
        public int? YearOfManufacture { get; set; }
        public string? Vin { get; set; }
        public string? EngineNo { get; set; }
        public DateOnly? TaxExpiryDate { get; set; }
        public decimal? Odometer { get; set; }
        public decimal? EngineCapacity { get; set; }
        public bool? FirstOwnership { get; set; }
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
        public IFormFile? Photo { get; set; }

        [Required]
        public string Note { get; set; } = string.Empty;
    }
}
