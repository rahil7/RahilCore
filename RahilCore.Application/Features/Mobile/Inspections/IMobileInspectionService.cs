using RahilCore.Application.Features.Mobile.Inspections.DTOs;

namespace RahilCore.Application.Features.Mobile.Inspections
{
    public interface IMobileInspectionService
    {
        Task<IReadOnlyList<MobileInspectionListDto>> GetInspections(string username, CancellationToken ct=default);
    }
}
