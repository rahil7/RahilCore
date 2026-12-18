namespace RahilCore.Application.Features.Inspections.Reports
{
    public sealed class InspectionReportDto
    {
        public string InspectionNo { get; set; } = string.Empty;
        public string InspectionDate { get; set; } = string.Empty;

        public string? InspectorNote { get; set; }

        public string? ScoreInfo { get; set; }
        public string? Disclaimer { get; set; }

        public string? MainPhotoUrl { get; set; }

        public bool IsFloodFree { get; set; }
        public bool IsMajorAccidentFree { get; set; }
        public bool ShowTires { get; set; }
        public bool ShowTestDrive { get; set; }
        public bool ShowEngine { get; set; }
        public InspectionReportVehicleDto Vehicle { get; set; } = new();

        public InspectionReportScoreDto Score { get; set; } = new();

        public InspectionReportDocument Documents { get; set; } = new();
        public InspectionReportTires? Tires { get; set; }
        public InspectionReportPoints InspectionPoints { get; set; } = new();

        public List<InspectionReportPhotoDto> VehiclePhotos { get; set; } = [];
        public List<InspectionReportPhotoDto> DamagePhotos { get; set; } = [];
    }

    public sealed class InspectionReportVehicleDto
    {
        public string? PlateNo { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public string? Variant { get; set; }
        public int? YearOfManufactur { get; set; }
        public string? ExteriorColor { get; set; }
        public string? BodyType { get; set; }
        public string? InteriorColor { get; set; }
        public string? InteriorMaterial { get; set; }
        public string? Vin { get; set; }
        public string? EngineNo { get; set; }
        public string? TaxExpiryDate { get; set; }
        public string? Odometer { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public decimal? EngineCapacity { get; set; }
        public string? OwnershipType { get; set; }
    }

    public sealed class InspectionReportScoreDto
    {
        public string? InteriorGrade { get; set; }
        public string? ExteriorGrade { get; set; }
        public string? EngineGrade { get; set; }
        public string? OverallGrade { get; set; }
    }

    public sealed class InspectionReportItem
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string StatusSymbol { get; set; } = string.Empty;
        public string StatusClass { get; set; } = string.Empty;
    }

    public sealed class InspectionReportDocument
    {
        public Dictionary<long, InspectionReportItem> Items { get; set; } = [];

        public string? Note { get; set; }
    }

    public sealed class InspectionReportTires
    {
        public InspectionReportTireItem FrontLeft { get; set; } = new();
        public InspectionReportTireItem RearLeft { get; set; } = new();
        public InspectionReportTireItem FrontRight { get; set; } = new();
        public InspectionReportTireItem RearRight { get; set; } = new();

        public string? Note { get; set; }
    }

    public sealed class InspectionReportTireItem
    {
        public string VelgType { get; set; } = "-";
        public string StatusSymbol { get; set; } = string.Empty;
        public string StatusClass { get; set; } = string.Empty;
    }

    public sealed class InspectionReportPoints
    {
        public Dictionary<long, InspectionReportPointItem> Items { get; set; } = [];
        public Dictionary<long, string?> Notes { get; set; } = [];
    }

    public sealed class InspectionReportPointItem
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string StatusSymbol { get; set; } = string.Empty;
        public string StatusClass { get; set; } = string.Empty;
    }

    public sealed class InspectionReportPhotoDto
    {
        public string Caption { get; set; } = string.Empty;
        public string? StorageKey { get; set; }
        public string? ImageUrl { get; set; }
        public int SortOrder { get; set; }
    }
}
