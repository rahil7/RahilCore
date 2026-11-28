using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Masters.DTOs;

namespace RahilCore.Application.Features.Mobile.Inspections.Response
{
    public sealed class MobileVehicleMasterResponse
    {
        public IReadOnlyList<MobileColorDto> Colors { get; set; } = [];
        public IReadOnlyList<MobileBrandDto> Brands { get; set; } = [];
        public IReadOnlyList<MobileModelDto> Models { get; set; } = [];
        public IReadOnlyList<MobileVariantDto> Variants { get; set; } = [];
    }
}
