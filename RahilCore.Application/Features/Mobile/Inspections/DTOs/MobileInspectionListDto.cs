namespace RahilCore.Application.Features.Mobile.Inspections.DTOs
{
    public class MobileInspectionListDto
    {
        public long InspectionId { get; set; }
        public string InspectionNo { get; set; } = string.Empty;
        public string OrderNo { get; set; } = string.Empty;

        public long AssignmentId { get; set; }

        public long FormId { get; set; }
        public string FormName { get; set; } = string.Empty;

        public long StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;

        public DateTime ScheduleAt { get; set; }

        public string CustomerCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public long CustomerTypeId { get; set; }
        public string CustomerTypeName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string? CustomerAddress { get; set; } = string.Empty;
        public string? CustomerCity { get; set; }

        public string? PlateNo { get; set; }
        public int? YearOfManufacture { get; set; }
        public string? Vin { get; set; }
        public string? EngineNo { get; set; }
        public DateOnly? TaxExpiryDate { get; set; }
        public decimal? Odometer { get; set; }
        public decimal? EngineCapacity { get; set; }
        public bool? FirstOwnership { get; set; }

        public long? BrandId { get; set; }
        public string? BrandName { get; set; }

        public long? ModelId { get; set; }
        public string? ModelName { get; set; }

        public long? VariantId { get; set; }
        public string? VariantName { get; set; }

        public long? ExteriorColorId { get; set; }
        public string? ExteriorColorName { get; set; }

        public long? BodyTypeId { get; set; }
        public string? BodyTypeName { get; set; }

        public long? InteriorColorId { get; set; }
        public string? InteriorColorName { get; set; }

        public long? InteriorMaterialId { get; set; }
        public string? InteriorMaterialName { get; set; }

        public long? FuelTypeId { get; set; }
        public string? FuelTypeName { get; set; }

        public long? TransmissionId { get; set; }
        public string? TransmissionName { get; set; }

        public long? OwnershipTypeId { get; set; }
        public string? OwnershipTypeName { get; set; }
    }
}
