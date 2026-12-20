using RahilCore.Application.Common.DTOs;

namespace RahilCore.Application.Features.Inspections.DTOs
{
    public sealed class TireOptions
    {
        public IReadOnlyList<FilterOptionDto> VelgTypes { get; set; } = [];
        public IReadOnlyList<FilterOptionDto> TierBrands { get; set; } = [];
    }
}
