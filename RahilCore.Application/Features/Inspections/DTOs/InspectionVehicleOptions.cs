using RahilCore.Application.Common.DTOs;

namespace RahilCore.Application.Features.Inspections.DTOs
{
    public sealed class InspectionVehicleOptions
    {
        public IReadOnlyList<FilterOptionDto> Colors { get; set; } = [];
        public IReadOnlyList<FilterOptionDto> Brands { get; set; } = [];
        public IReadOnlyList<FilterOptionDto> BodyTypes { get; set; } = [];
        public IReadOnlyList<FilterOptionDto> Materials { get; set; } = [];
        public IReadOnlyList<FilterOptionDto> FuelTypes { get; set; } = [];
        public IReadOnlyList<FilterOptionDto> Transmissions { get; set; } = [];
        public IReadOnlyList<FilterOptionDto> OwnershipTypes { get; set; } = [];
    }
}
