using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Inspections.Queries;

namespace RahilCore.Application.Features.Inspections
{
    public interface IInspectionService
    {
        Task<InspectionDetailDto?> GetDetail(long id, CancellationToken ct = default);
        Task<InspectionFilterOptions?> GetFilterOptionsAsync(CancellationToken ct = default);
        Task<(IReadOnlyList<InspectionListDto> items, int totalItems)> GetPagedAsync(InspectionListQuery query, CancellationToken ct=default);
        Task<InspectionScroingDetailDto?> GetScoring(long id, CancellationToken ct = default);
        Task<FileAccessDto> GetVehicleImage(long vehicleId, CancellationToken ct = default);
    }
}
