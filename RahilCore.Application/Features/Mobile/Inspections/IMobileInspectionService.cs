using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Request;
using RahilCore.Application.Features.Mobile.Inspections.Response;

namespace RahilCore.Application.Features.Mobile.Inspections
{
    public interface IMobileInspectionService
    {
        Task<IReadOnlyList<MobileInspectionListDto>> GetInspections(string username, CancellationToken ct = default);
        Task<SubmitInspectionResponse> Submit(long id, long assignmentId, InspectionSubmitRequest request, string username, CancellationToken ct = default);
        Task<UploadInspectionFilesResponse> UploadFiles(long id, long assignmentId, UploadInspectionFilesRequest request, string username, CancellationToken ct = default);
    }
}
