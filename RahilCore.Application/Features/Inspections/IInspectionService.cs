using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Inspections.Queries;
using RahilCore.Application.Features.Inspections.Request;

namespace RahilCore.Application.Features.Inspections
{
    public interface IInspectionService
    {
        Task ApprovalScoring(long id, InspectionApprovalScoringRequest request, string username, CancellationToken ct = default);
        Task DamageAdd(long id, string username, DamageAddRequest request, CancellationToken ct = default);
        Task DamageUpdate(long id, long damageId, string username, DamageUpdateRequest request, CancellationToken ct = default);
        Task<FileDownloadDto?> DownloadVehiclePhoto(long id, long vehicleId, CancellationToken ct = default);
        Task<IReadOnlyList<FilterOptionDto>> GetDamageAreaItems(long id,long areaId, CancellationToken ct = default);
        Task<DamageOptions?> GetDamageOptions(CancellationToken ct = default);
        Task<FileDownloadDto?> GetDamagePhoto(long id, long damageId, CancellationToken ct = default);
        Task<InspectionDetailDto?> GetDetail(long id, CancellationToken ct = default);
        Task<InspectionFilterOptions?> GetFilterOptions(CancellationToken ct = default);
        Task<FileDownloadDto?> GetItemPhoto(long id, long itemId, CancellationToken ct = default);
        Task<(IReadOnlyList<InspectionListDto> items, int totalItems)> GetPagedAsync(InspectionListQuery query, CancellationToken ct=default);
        Task<InspectionScroingDetailDto?> GetScoring(long id, CancellationToken ct = default);
        Task<IReadOnlyList<InspectionScoringDamageDto>?> GetScoringDamages(long id, CancellationToken ct = default);
        Task<IReadOnlyList<FileAccessDto>?> GetScoringPhotos(long id, long itemId, CancellationToken ct = default);
        Task<InspectionScoringResultDto?> GetScoringResults(long id, CancellationToken ct = default);
        Task<TireOptions?> GetTierOptions(CancellationToken ct = default);
        Task<FileAccessDto> GetVehicleImage(long vehicleId, CancellationToken ct = default);
        Task<InspectionVehicleOptions?> GetVehicleOptions(CancellationToken ct = default);
        Task ItemPhotoUpdate(long id, string username, long itemId, InspectionPhotoUpdateRequest request, CancellationToken ct = default);
        Task ItemUpdate(long id, long itemId, string username, InspectionItemUpdateRequest request, CancellationToken ct = default);
        Task RejectScoring(long id, InspectionApprovalScoringRequest request, string username, CancellationToken ct = default);
        Task RevisionScoring(long id, InspectionApprovalScoringRequest request, string username, CancellationToken ct = default);
        Task SendReport(long id, string username, CancellationToken ct = default);
        Task StartScoring(long id, string username, CancellationToken ct = default);
        Task SubmitScoring(long id, InspectionSubmitScoringRequest request, string username, CancellationToken ct = default);
        Task TireUpdate(long id, string username, InspectionTireRequest request, CancellationToken ct = default);
        Task VehicleUpdate(long id, long vehicleId, string username, VehicleUpdateRequest request, CancellationToken ct = default);

        Task<FileDownloadDto?> ReportDownload(long id, CancellationToken ct = default);
        Task<FileDownloadDto?> CertificateDownload(long id, CancellationToken ct = default);
    }
}
