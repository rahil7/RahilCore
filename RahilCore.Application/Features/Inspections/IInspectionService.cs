using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Inspections.Queries;
using RahilCore.Application.Features.Inspections.Request;

namespace RahilCore.Application.Features.Inspections
{
    public interface IInspectionService
    {
        Task ApprovalScoring(long id, InspectionApprovalScoringRequest request, string username, CancellationToken ct = default);
        Task<InspectionDetailDto?> GetDetail(long id, CancellationToken ct = default);
        Task<InspectionFilterOptions?> GetFilterOptionsAsync(CancellationToken ct = default);
        Task<FileDownloadDto?> GetItemPhoto(long id, long itemId, CancellationToken ct);
        Task<(IReadOnlyList<InspectionListDto> items, int totalItems)> GetPagedAsync(InspectionListQuery query, CancellationToken ct=default);
        Task<InspectionScroingDetailDto?> GetScoring(long id, CancellationToken ct = default);
        Task<IReadOnlyList<InspectionScoringDamageDto>?> GetScoringDamages(long id, CancellationToken ct = default);
        Task<IReadOnlyList<FileAccessDto>?> GetScoringPhotos(long id, long itemId, CancellationToken ct = default);
        Task<InspectionScoringResultDto?> GetScoringResults(long id, CancellationToken ct = default);
        Task<TireOptions?> GetTierOptionsAsync(CancellationToken ct = default);
        Task<FileAccessDto> GetVehicleImage(long vehicleId, CancellationToken ct = default);
        Task ItemPhotoUpdate(long id, string username, long itemId, InspectionPhotoUpdateRequest request, CancellationToken ct = default);
        Task ItemUpdate(long id, long itemId, string username, InspectionItemUpdateRequest request, CancellationToken ct = default);
        Task RejectScoring(long id, InspectionApprovalScoringRequest request, string username, CancellationToken ct = default);
        Task StartScoring(long id, string username, CancellationToken ct = default);
        Task SubmitScoring(long id, InspectionSubmitScoringRequest request, string username, CancellationToken ct = default);
        Task TireUpdate(long id, string username, InspectionTireRequest request, CancellationToken ct = default);
    }
}
