using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Masters.DTOs;
using RahilCore.Domain.Entities;

namespace RahilCore.Application.Features.Vehicles
{
    public interface IVehicleRepository
    {
        void Add(VehicleEn vehicle);
        void AddRange(IEnumerable<VehicleEn> vehicles);

        Task<bool> IsValidBrandModelVariantAsync(long brandId, long modelId, long variantId, CancellationToken ct = default);
        Task<bool> ExistsColorAsync(long colorId, CancellationToken ct = default);
        Task<IReadOnlyList<FilterOptionDto>> GetColorLookup(CancellationToken ct = default);
        Task<IReadOnlyList<FilterOptionDto>> GetBrandLookup(CancellationToken ct = default);
        Task<IReadOnlyList<FilterOptionDto>?> GetModelLookup(long brandId, CancellationToken ct = default);
        Task<IReadOnlyList<FilterOptionDto>?> GetVariantLookup(long modelId, CancellationToken ct = default);
        Task<VehicleEn?> GetByIdAsync(long vehicleId, CancellationToken ct = default);
        void DeleteVehicle(VehicleEn vehicle);
        Task<IReadOnlyList<MobileBrandDto>> GetMobileBrandLookup(CancellationToken ct = default);
        Task<IReadOnlyList<MobileModelDto>> GetMobileModelLookup(CancellationToken ct = default);
        Task<IReadOnlyList<MobileVariantDto>> GetMobileVariantLookup(CancellationToken ct = default);
        Task<IReadOnlyList<MobileColorDto>> GetMobileColorLookup(CancellationToken ct = default);
    }
}
