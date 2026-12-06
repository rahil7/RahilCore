using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Request;

namespace RahilCore.Application.Features.Mobile.Inspections
{
    public interface IMobileInspectionService
    {
        Task<IReadOnlyList<MobileInspectionListDto>> GetInspections(string username, CancellationToken ct = default);
        Task<long> Submit(long id, long assignmentId, InspectionSubmitRequest request, string username, CancellationToken ct = default);
    }
}
