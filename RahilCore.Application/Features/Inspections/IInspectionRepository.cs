using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Inspections.Queries;
using RahilCore.Application.Features.Inspections.Reports;
using RahilCore.Application.Features.Mastrers;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Masters.DTOs;
using RahilCore.Domain.Entities;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Domain.Entities.Orders;
using RahilCore.Infrastructure.Persistence.Configurations.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.MasterData;

namespace RahilCore.Application.Features.Inspections
{
    public interface IInspectionRepository
    {
        void AddRange(IEnumerable<InspectionEn> inspections);
        void Add(InspectionEn inspection);
        Task<IReadOnlyList<FilterOptionDto>> GetInspFormsForFilter(CancellationToken ct = default);
        Task<InspectionEn?> GetByOrderItemId(long orderItemId, CancellationToken ct = default);
        void Delete(InspectionEn inspection);
        Task DeleteByOrderItemId(long orderItemId, CancellationToken ct = default);
        Task<(IReadOnlyList<InspectionListDto> items, int totalItems)> GetPagedAsync(InspectionListQuery query, CancellationToken ct = default);
        Task<InspectionEn?> GetDetail(long id, CancellationToken ct = default);
        Task<InspectionEn?> GetScoring(long id, CancellationToken ct = default);
        Task<InspectionEn?> GetInspectionById(long id, CancellationToken ct = default);
        void AddHistory(InspectionStatusHistoryEn inspectionStatusHistories);
        void AddHistoryRange(List<InspectionStatusHistoryEn> inspectionStatusHistories);
        Task<IReadOnlyList<MasterInspectionFormItemEn>> GetItemScoring(long id, CancellationToken ct = default);
        Task<IReadOnlyList<MasterInspectionFormItemEn>> GetMobileInspectionForm(CancellationToken ct = default);
        Task<IReadOnlyList<MobileInspectionListDto>> GetMobileInspections(string username, CancellationToken ct = default);
        Task<IReadOnlyList<MobileDamageNoteDto>?> GetMobileDamageNotes(CancellationToken ct = default);
        Task<InspectionEn?> GetMobileInspection(long id, CancellationToken ct = default);
        Task<InspectionOrderAssignmentEn?> GetMobileAssignment(long assignmentId, CancellationToken ct = default);
        void AddResultRange(IEnumerable<InspectionResultEn> results, CancellationToken ct = default);
        void AddDamageResultRange(IEnumerable<InspectionDamageResultEn> damageResults, CancellationToken ct = default);
        void AddResultFileRange(IEnumerable<InspectionResultFileEn> resultFiles, CancellationToken ct = default);
        void AddDamageResultFileRange(IEnumerable<InspectionDamageResultFileEn> damageFiles, CancellationToken ct = default);
        void AddSubmissionFileRange(IEnumerable<InspectionSubmissionFileEn> submissionFiles, CancellationToken ct = default);
        Task<List<InspectionSubmissionFileEn>> GetSubmissionFiles(long id, List<long> serverFileIds, CancellationToken ct = default);
        Task<List<InspectionResultFileEn>> GetResultFilesByLocalFileIds(List<Guid> localFileIds, CancellationToken ct);
        Task<List<InspectionDamageResultFileEn>> GetDamageResultFilesByLocalFileIdsAsync(List<Guid> localFileIds, CancellationToken ct);
        Task<List<InspectionSubmissionFileEn>> GetSubmissionFilesByInspectionId(long inspectionId, CancellationToken ct = default);
        Task<IReadOnlyList<InspectionResultFileEn>> GetResultFiles(long id, long itemId, CancellationToken ct = default);
        Task<IReadOnlyList<InspectionDamageResultEn>> GetDamageResults(long id, CancellationToken ct = default);
        Task<InspectionScoringEn> CreateScoring(long inspectionId, string username, CancellationToken ct = default);
        Task<InspectionScoringEn?> GetActiveScoring(long inspectionId, CancellationToken ct = default);
        Task<InspectionScoringEn?> GetPendingApprovalScoring(long inspectionId, CancellationToken ct = default);
        Task<InspectionEn?> GetInspForUpdate(long id, CancellationToken ct = default);
        Task<IReadOnlyList<InspectionHistoryDto>> GetHistories(long inspectionId, CancellationToken ct = default);
        Task<InspectionEn?> GetInspectionReport(long inspectionId, CancellationToken ct = default);
        Task<InspectionReportDocument> GetReportDocuments(long inspectionId, long formId, CancellationToken ct = default);
        Task<InspectionReportTires> GetReportTires(long inspectionId, long formId, CancellationToken ct = default);
        Task<InspectionReportPoints> GetReportPoints(long inspectionId, long formId, CancellationToken ct = default);
        Task<List<InspectionReportPhotoDto>> GetReportVehiclePhotos(long inspectionId, long formId, CancellationToken ct = default);
        Task<List<InspectionReportPhotoDto>> GetReportDamagePhotos(long inspectionId, long formId, CancellationToken ct = default);
        Task<InspectionResultEn?> GetInspItemForUpdate(long id, long itemId, CancellationToken ct = default);
        Task<InspectionResultEn?> GetInspItemPhotoForUpdate(long id, long itemId, CancellationToken ct = default);
        Task<InspectionSubmissionFileEn?> GetSubmissinFile(long inspectionId, string objectKey, CancellationToken ct = default);
        Task<InspectionResultFileEn?> GetInspItemPhoto(long itemId, CancellationToken ct = default);
        Task<InspectionDamageResultFileEn?> GetInspDamagePhoto(long damageId, CancellationToken ct = default);
        Task<IReadOnlyList<DamageNoteDto>> GetDamageNotes(CancellationToken ct = default);
        Task<IReadOnlyList<FilterOptionDto>> GetDamageAreaItems(long id, long areaId, CancellationToken ct = default);
        Task<InspectionDamageResultEn?> GetDamageForUpdate(long id, long damageId, CancellationToken ct = default);
        Task<bool> ExistsDamageItem(long id, long formId, long damageAreaId, long damageItemId, CancellationToken ct = default);
        Task<bool> ExistsDamageNote(long damageNoteId, CancellationToken ct = default);
        void AddDamageResult(InspectionDamageResultEn inspectionDamageResultEn);
        void AddDamageFile(InspectionDamageResultFileEn inspectionDamageResultFileEn);
        void AddSubmissionFile(InspectionSubmissionFileEn inspectionSubmissionFileEn);
        Task<InspectionEn?> GetInspVehicleForUpdate(long id, long vehicleId, CancellationToken ct);
        Task<VehicleEn?> GetInspVehiclePhoto(long id, long vehicleId, CancellationToken ct);

        Task<InspectionEmailLogEn?> GetEmailLogForUpdate(long inspectionId, CancellationToken ct = default);
        void AddEmailAttempt(InspectionEmailAttemptEn entity);
        Task ResetEmailLog(long inspectionId, string username, string recipientEmail, CancellationToken ct = default);
        Task<InspectionEn?> GetInspectionForSendReport(long id, CancellationToken ct = default);
        Task<InspectionEmailAttemptEn?> GetEmailAttempt(long id, CancellationToken ct = default);
        Task<string> CreatePublicAccessToken(long inspectionId, string username, CancellationToken ct = default);
        Task ActivatePublicAccessToken(long inspectionId, string token, string username, CancellationToken ct = default);
        Task<InspectionPublicAccessEn?> GetPublicAccessByTokenHash(string tokenHash, CancellationToken ct = default);
    }
}
