using Microsoft.Extensions.Logging;
using RahilCore.Application.Abstractions.Persistence;
using RahilCore.Application.Abstractions.Storage;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Common.Exceptions;
using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Request;
using RahilCore.Application.Features.Mobile.Inspections.Response;
using RahilCore.Domain.Entities;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.Inspections;

namespace RahilCore.Application.Features.Mobile.Inspections
{
    public sealed class MobileInspectionService(
            IUnitOfWork uow,
            IInspectionRepository inspectionRepo,
            IObjectStorageService objectStorageService,
            ILogger<MobileInspectionService> logger,
            IActivityRepository activityRepo
        ) : IMobileInspectionService
    {
        public async Task<IReadOnlyList<MobileInspectionListDto>> GetInspections(string username, CancellationToken ct)
        {
            var result = await inspectionRepo.GetMobileInspections(username, ct);

            return result;
        }

        public async Task<SubmitInspectionResponse> Submit(long id, long assignmentId, InspectionSubmitRequest request,string username, CancellationToken ct = default)
        {
            // =========================================================
            // 1. Validate Request
            // =========================================================

            ArgumentNullException.ThrowIfNull(request);

            if (string.IsNullOrWhiteSpace(username))
                throw new BusinessException(400, "User tidak valid.");

            if (request.ClientSubmissionId == Guid.Empty)
                throw new BusinessException(400, "Client submission ID tidak valid.");

            // =========================================================
            // 2. Get Inspection
            // =========================================================

            var inspection = await inspectionRepo.GetMobileInspection(id, ct);

            if (inspection is null)
                throw new BusinessException(404, "Inspection tidak ditemukan.");

            if (inspection.OrderItem?.Order is null)
                throw new BusinessException(400, "Data order inspection tidak ditemukan.");

            if (inspection.OrderItem.Vehicle is null)
                throw new BusinessException(400, "Data vehicle tidak ditemukan.");

            var order = inspection.OrderItem.Order;
            var vehicle = inspection.OrderItem.Vehicle;

            // =========================================================
            // 3. Validate Order
            // =========================================================

            if (order.StatusId != OrderStatus.INSPECTOR_ASSIGNED)
                throw new BusinessException(400, "Order tidak dalam status Inspector Assigned.");

            // =========================================================
            // 4. Validate Inspection Status
            // =========================================================

            if (inspection.StatusId == InspectionStatus.SUBMITED)
                throw new BusinessException(400, "Inspection sudah selesai disubmit.");

            // =========================================================
            // 5. Validate Assignment
            // =========================================================

            var assignment = await inspectionRepo.GetMobileAssignment(assignmentId, ct);

            if (assignment is null)
                throw new BusinessException(400, "Assignment tidak ditemukan.");

            if (assignment.InspectorUsername != username)
                throw new BusinessException(400, "Assignment sudah dialihkan ke inspector lain.");

            if (assignment.EndedAt.HasValue)
                throw new BusinessException(400, "Assignment sudah berakhir.");

            if (assignment.OrderId != inspection.OrderItem.OrderId)
                throw new BusinessException(400, "Assignment tidak sesuai dengan inspection.");

            // =========================================================
            // Check Existing Submission
            // =========================================================

            if (inspection.StatusId == InspectionStatus.AWAITING_PHOTO)
            {
                if (inspection.ClientSubmissionId != request.ClientSubmissionId)
                {
                    throw new BusinessException(
                        409,
                        "Inspection sudah disubmit dengan submission ID berbeda.");
                }

                var existingFiles =
                    await inspectionRepo.GetSubmissionFilesByInspectionIdAsync(
                        inspection.Id,
                        ct);

                return new SubmitInspectionResponse
                {
                    InspectionId = inspection.Id,
                    ClientSubmissionId = request.ClientSubmissionId,
                    Status = "AWAITING_PHOTO",
                    Files = existingFiles.Select(x => new SubmitInspectionFileResponseDto
                    {
                        LocalFileId = x.LocalFileId,
                        ServerFileId = x.Id,
                        FileCategory = x.FileCategory,
                        UploadStatus = x.UploadStatus
                    }).ToList()
                };
            }

            if (inspection.StatusId == InspectionStatus.SUBMITED)
            {
                throw new BusinessException(
                    400,
                    "Inspection sudah selesai disubmit.");
            }

            // =========================================================
            // 6. Validate Inspection Time
            // =========================================================

            if (!request.StartedAt.HasValue)
                throw new BusinessException(400, "Waktu mulai inspection wajib diisi.");

            if (!request.SubmittedAt.HasValue)
                throw new BusinessException(400, "Waktu submit inspection wajib diisi.");

            if (request.StartedAt.Value > request.SubmittedAt.Value)
                throw new BusinessException(400, "Waktu mulai tidak boleh setelah waktu submit.");

            // =========================================================
            // 7. Validate Signature
            // =========================================================

            if (request.Signature is null)
                throw new BusinessException(400, "Signature wajib dilampirkan.");

            // =========================================================
            // 8. Validate Items
            // =========================================================

            if (request.Items is null || request.Items.Count == 0)
                throw new BusinessException(400, "Hasil inspection belum tersedia.");

            if (request.Items.Any(x => x.FormItemId <= 0))
                throw new BusinessException(400, "Form item ID tidak valid.");

            if (request.Items.GroupBy(x => x.FormItemId).Any(g => g.Count() > 1))
                throw new BusinessException(400, "Terdapat form item yang duplikat.");

            if (request.Items.Any(x => string.IsNullOrWhiteSpace(x.Value)))
                throw new BusinessException(400, "Value hasil inspection wajib diisi.");

            // =========================================================
            // 9. Validate Damage Items
            // =========================================================

            if (request.DamageItems is not null)
            {
                if (request.DamageItems.Any(x => x.FormItemId <= 0))
                    throw new BusinessException(400, "Damage form item ID tidak valid.");

                if (request.DamageItems.Any(x =>
                    x.SourceType != "INSPECTION_ITEM" &&
                    x.SourceType != "MANUAL"))
                {
                    throw new BusinessException(400, "Source type damage tidak valid.");
                }

                if (request.DamageItems.Any(x =>
                    !x.NoteId.HasValue || x.NoteId.Value <= 0))
                {
                    throw new BusinessException(400, "Damage note wajib dipilih.");
                }

                if (request.DamageItems
                    .GroupBy(x => new
                    {
                        x.FormItemId,
                        x.SourceType,
                        x.NoteId
                    })
                    .Any(g => g.Count() > 1))
                {
                    throw new BusinessException(400, "Terdapat damage item yang duplikat.");
                }
            }

            // =========================================================
            // 10. Collect All Files
            // =========================================================

            var itemPhotos = request.Items
                .Where(x => x.Photos is not null)
                .SelectMany(x => x.Photos!)
                .ToList();

            var damagePhotos = request.DamageItems?
                .Where(x => x.Photos is not null)
                .SelectMany(x => x.Photos!)
                .ToList() ?? [];

            var allFiles = new List<InspectionFileDto>
            {
                request.Signature
            };

            if (request.VehiclePhoto is not null)
                allFiles.Add(request.VehiclePhoto);

            allFiles.AddRange(itemPhotos);
            allFiles.AddRange(damagePhotos);

            // =========================================================
            // 11. Validate All File Metadata
            // =========================================================

            if (allFiles.Any(x => x.LocalFileId == Guid.Empty))
                throw new BusinessException(400, "LocalFileId file tidak valid.");

            if (allFiles.Any(x => string.IsNullOrWhiteSpace(x.FileName)))
                throw new BusinessException(400, "Nama file wajib diisi.");

            if (allFiles.Any(x => string.IsNullOrWhiteSpace(x.ContentType)))
                throw new BusinessException(400, "Content type file tidak valid.");

            if (allFiles.Any(x => x.FileSize <= 0))
                throw new BusinessException(400, "Ukuran file tidak valid.");

            var localFileIds = allFiles
                .Select(x => x.LocalFileId)
                .ToList();

            if (localFileIds.Distinct().Count() != localFileIds.Count)
                throw new BusinessException(400, "Terdapat LocalFileId file yang duplikat.");

            // =========================================================
            // 12. Prepare Transaction
            // =========================================================

            var now = DateTime.UtcNow;
            var note = request.Note?.Trim();

            await uow.BeginTransactionAsync(ct);

            try
            {
                // -----------------------------------------------------
                // 12.1 Update Vehicle
                // -----------------------------------------------------

                vehicle.PlateNo = request.PlateNo?.Trim();
                vehicle.YearOfManufacture = request.YearOfManufacture;
                vehicle.Vin = request.Vin?.Trim();
                vehicle.EngineNo = request.EngineNo?.Trim();
                vehicle.TaxExpiryDate = request.TaxExpiryDate;
                vehicle.Odometer = request.Odometer;
                vehicle.EngineCapacity = request.EngineCapacity;
                vehicle.BrandId = request.BrandId;
                vehicle.ModelId = request.ModelId;
                vehicle.VariantId = request.VariantId;
                vehicle.BodyTypeId = request.BodyTypeId;
                vehicle.ExteriorColorId = request.ExteriorColorId;
                vehicle.InteriorColorId = request.InteriorColorId;
                vehicle.InteriorMaterialId = request.InteriorMaterialId;
                vehicle.FuelTypeId = request.FuelTypeId;
                vehicle.TransmissionId = request.TransmissionId;
                vehicle.OwnershipTypeId = request.OwnershipTypeId;
                vehicle.FirstOwnership = request.FirstOwnership;

                vehicle.UpdatedAt = now;
                vehicle.UpdatedBy = username;
                vehicle.UpdatedNote = note;

                // -----------------------------------------------------
                // 12.2 Update Inspection
                // -----------------------------------------------------

                inspection.StatusId = InspectionStatus.AWAITING_PHOTO;
                inspection.ClientSubmissionId = request.ClientSubmissionId;
                inspection.StartedAt = request.StartedAt;
                inspection.SubmittedAt = request.SubmittedAt;
                inspection.ReceivedAt = now;
                inspection.SubmittedBy = username;
                inspection.IsOptimal = request.IsOptimal;
                inspection.IsTestDrive = request.IsTestDrive;
                inspection.IsRepaint = request.IsRepaint;
                inspection.InspectionNote = note;
                inspection.UpdatedAt = now;
                inspection.UpdatedBy = username;
                inspection.UpdatedNote = note;

                // -----------------------------------------------------
                // 12.3 Insert Inspection Results
                // -----------------------------------------------------

                var results = request.Items
                    .Select(item => new InspectionResultEn
                    {
                        InspectionId = inspection.Id,
                        FormItemId = item.FormItemId,
                        Value = item.Value,
                        Note = item.Note?.Trim(),
                        CreatedAt = now,
                        CreatedBy = username
                    })
                    .ToList();

                inspectionRepo.AddResultRange(results, ct);

                // -----------------------------------------------------
                // 12.4 Insert Damage Results
                // -----------------------------------------------------

                var damageResults = new List<InspectionDamageResultEn>();

                if (request.DamageItems is { Count: > 0 })
                {
                    damageResults = request.DamageItems
                        .Select(item => new InspectionDamageResultEn
                        {
                            InspectionId = inspection.Id,
                            FormItemId = item.FormItemId,
                            SourceType = item.SourceType,
                            NoteId = item.NoteId!.Value,
                            Note = item.Note?.Trim(),
                            CreatedAt = now,
                            CreatedBy = username
                        })
                        .ToList();

                    inspectionRepo.AddDamageResultRange(damageResults, ct);
                }

                // Save to generate Result IDs
                await uow.SaveChangesAsync(ct);

                // -----------------------------------------------------
                // 12.5 Insert Inspection Result Files
                // -----------------------------------------------------

                var resultLookup = results.ToDictionary(x => x.FormItemId);

                var inspectionResultFilesToInsert = request.Items
                    .SelectMany(item =>
                    {
                        var result = resultLookup[item.FormItemId];

                        return (item.Photos ?? [])
                            .Select((photo, index) => new InspectionResultFileEn
                            {
                                ResultId = result.Id,
                                LocalFileId = photo.LocalFileId,
                                FileName = photo.FileName,
                                ObjectKey = string.Empty,
                                ContentType = FileContentTypes.Webp,
                                FileSize = photo.FileSize,
                                SortNo = index + 1,
                                CreatedAt = now,
                                CreatedBy = username
                            });
                    })
                    .ToList();

                if (inspectionResultFilesToInsert.Count > 0)
                {
                    inspectionRepo.AddResultFileRange(inspectionResultFilesToInsert,ct);
                }

                // -----------------------------------------------------
                // 12.6 Insert Damage Result Files
                // -----------------------------------------------------

                var damageResultFilesToInsert = new List<InspectionDamageResultFileEn>();

                if (request.DamageItems is { Count: > 0 })
                {
                    var damageResultLookup = damageResults.ToDictionary(x => (x.FormItemId, x.SourceType, x.NoteId));

                    damageResultFilesToInsert = request.DamageItems
                        .SelectMany(item =>
                        {
                            var damageResult = damageResultLookup[
                                (item.FormItemId, item.SourceType, item.NoteId!.Value)];

                            return (item.Photos ?? [])
                                .Select((photo, index) => new InspectionDamageResultFileEn
                                {
                                    ResultId = damageResult.Id,
                                    LocalFileId = photo.LocalFileId,
                                    FileName = photo.FileName,
                                    ObjectKey = null,
                                    ContentType = FileContentTypes.Webp,
                                    FileSize = photo.FileSize,
                                    SortNo = index + 1,
                                    CreatedAt = now,
                                    CreatedBy = username
                                });
                        })
                        .ToList();

                    if (damageResultFilesToInsert.Count > 0)
                    {
                        inspectionRepo.AddDamageResultFileRange(
                            damageResultFilesToInsert,
                            ct);
                    }
                }

                // -----------------------------------------------------
                // 12.7 Insert Submission Files
                // -----------------------------------------------------

                var submissionFiles = new List<InspectionSubmissionFileEn>
                {
                    new()
                    {
                        InspectionId = inspection.Id,
                        LocalFileId = request.Signature.LocalFileId,
                        FileCategory = InspectionFileCategory.SIGNATURE,
                        FileName = request.Signature.FileName,
                        ContentType = FileContentTypes.Webp,
                        FileSize = request.Signature.FileSize,
                        UploadStatus = "PENDING",
                        CreatedAt = now,
                        CreatedBy = username
                    }
                };

                // Vehicle Photo
                if (request.VehiclePhoto is not null)
                {
                    submissionFiles.Add(new InspectionSubmissionFileEn
                    {
                        InspectionId = inspection.Id,
                        LocalFileId = request.VehiclePhoto.LocalFileId,
                        FileCategory = InspectionFileCategory.VEHICLE_PHOTO,
                        FileName = request.VehiclePhoto.FileName,
                        ContentType = FileContentTypes.Webp,
                        FileSize = request.VehiclePhoto.FileSize,
                        UploadStatus = "PENDING",
                        CreatedAt = now,
                        CreatedBy = username
                    });
                }

                // Inspection Result Photos
                submissionFiles.AddRange(
                    itemPhotos.Select(photo => new InspectionSubmissionFileEn
                    {
                        InspectionId = inspection.Id,
                        LocalFileId = photo.LocalFileId,
                        FileCategory = InspectionFileCategory.INSPECTION_RESULT,
                        FileName = photo.FileName,
                        ContentType = FileContentTypes.Webp,
                        FileSize = photo.FileSize,
                        UploadStatus = "PENDING",
                        CreatedAt = now,
                        CreatedBy = username
                    }));

                // Damage Result Photos
                submissionFiles.AddRange(
                    damagePhotos.Select(photo => new InspectionSubmissionFileEn
                    {
                        InspectionId = inspection.Id,
                        LocalFileId = photo.LocalFileId,
                        FileCategory = InspectionFileCategory.DAMAGE_RESULT,
                        FileName = photo.FileName,
                        ContentType = FileContentTypes.Webp,
                        FileSize = photo.FileSize,
                        UploadStatus = "PENDING",
                        CreatedAt = now,
                        CreatedBy = username
                    }));

                inspectionRepo.AddSubmissionFileRange(submissionFiles, ct);

                // -----------------------------------------------------
                // 12.8 Save and Commit
                // -----------------------------------------------------

                inspectionRepo.AddHistory(new InspectionStatusHistoryEn
                {
                    InspectionId = inspection.Id,
                    FromStatusId = InspectionStatus.PENDING,
                    ToStatusId = InspectionStatus.AWAITING_PHOTO,
                    CreatedAt = now,
                    CreatedBy = username,
                    CreatedNote = note
                });

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = order.Id,
                    OrderItemId = inspection.OrderItem.Id,
                    EntityId = inspection.Id,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_SUBMIT_DATA,
                    Description = "Inspector Submit Data",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = null
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);

                return new SubmitInspectionResponse
                {
                    InspectionId = inspection.Id,
                    ClientSubmissionId = request.ClientSubmissionId,
                    Status = "AWAITING_PHOTO",
                    Files = submissionFiles.Select(x => new SubmitInspectionFileResponseDto
                    {
                        LocalFileId = x.LocalFileId,
                        ServerFileId = x.Id,
                        FileCategory = x.FileCategory,
                        UploadStatus = x.UploadStatus
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                try
                {
                    await uow.RollbackAsync(CancellationToken.None);
                }
                catch (Exception rollbackEx)
                {
                    logger.LogError(
                        rollbackEx,
                        "Failed to rollback inspection submission. InspectionId: {InspectionId}",
                        id);
                }

                logger.LogError(
                    ex,
                    "Failed to submit inspection. InspectionId: {InspectionId}, Username: {Username}",
                    id,
                    username);

                throw;
            }
        }

        public async Task<UploadInspectionFilesResponse> UploadFiles(long id, long assignmentId, UploadInspectionFilesRequest request, string username, CancellationToken ct = default)
        {
            logger.LogWarning("[UPLOAD ENTRY CHECK] UploadFiles V4 reached. Build: 20261212-02. InspectionId: {InspectionId}", id);

            logger.LogInformation("[UPLOAD] Started. InspectionId: {InspectionId}, AssignmentId: {AssignmentId}, Username: {Username}", id, assignmentId, username);

            // =========================================================
            // 1. Validate Request
            // =========================================================

            ArgumentNullException.ThrowIfNull(request);

            if (string.IsNullOrWhiteSpace(username))
                throw new BusinessException(400, "User tidak valid.");

            if (request.Files is null || request.Files.Count == 0)
                throw new BusinessException(400, "File upload belum tersedia.");

            if (request.Files.Count > 10)
                throw new BusinessException(400, "Maksimal 10 file dalam satu kali upload.");

            var serverFileIds = request.Files
                .Select(x => x.ServerFileId)
                .ToList();

            if (serverFileIds.Any(x => x <= 0))
                throw new BusinessException(400, "Server file ID tidak valid.");

            if (serverFileIds.Distinct().Count() != serverFileIds.Count)
                throw new BusinessException(400, "Terdapat ServerFileId yang duplikat.");

            if (request.Files.Any(x => x.File is null || x.File.Length <= 0))
                throw new BusinessException(400, "File tidak valid.");

            logger.LogInformation("[UPLOAD] Request validation passed. TotalFiles: {TotalFiles}", request.Files.Count);

            // =========================================================
            // 2. Get Inspection
            // =========================================================

            var inspection = await inspectionRepo.GetMobileInspection(id, ct);

            if (inspection is null)
                throw new BusinessException(404, "Inspection tidak ditemukan.");

            if (inspection.StatusId != InspectionStatus.AWAITING_PHOTO &&
               inspection.StatusId != InspectionStatus.SUBMITED)
                throw new BusinessException(400, "Inspection belum siap untuk upload file.");

            if (inspection.OrderItem?.Vehicle is null)
                throw new BusinessException(400, "Data vehicle tidak ditemukan.");

            var order = inspection.OrderItem.Order;

            if (order is null)
                throw new BusinessException(400, "Order tidak ditemukan.");

            var vehicle = inspection.OrderItem.Vehicle;

            // =========================================================
            // 3. Validate Assignment
            // =========================================================

            var assignment = await inspectionRepo.GetMobileAssignment(assignmentId, ct);

            if (assignment is null)
                throw new BusinessException(400, "Assignment tidak ditemukan.");

            if (assignment.InspectorUsername != username)
                throw new BusinessException(400, "Assignment sudah dialihkan ke inspector lain.");

            if (assignment.EndedAt.HasValue)
                throw new BusinessException(400, "Assignment sudah berakhir.");

            if (assignment.OrderId != inspection.OrderItem.OrderId)
                throw new BusinessException(400, "Assignment tidak sesuai dengan inspection.");

            // =========================================================
            // 4. Get Submission File Metadata
            // =========================================================

            var submissionFiles = await inspectionRepo.GetSubmissionFilesAsync(id, serverFileIds, ct);

            if (submissionFiles.Count != serverFileIds.Count)
                throw new BusinessException(400, "Terdapat file yang tidak ditemukan.");

            var submissionFileLookup = submissionFiles.ToDictionary(x => x.Id);

            // =========================================================
            // 5. Validate File Category
            // =========================================================

            var allowedCategories = new[]
            {
                 InspectionFileCategory.SIGNATURE,
                 InspectionFileCategory.VEHICLE_PHOTO,
                 InspectionFileCategory.INSPECTION_RESULT,
                 InspectionFileCategory.DAMAGE_RESULT
             };

            if (submissionFiles.Any(x => !allowedCategories.Contains(x.FileCategory)))
                throw new BusinessException(400, "Kategori file tidak valid.");

            // =========================================================
            // 6. Get Detail File Metadata
            // =========================================================

            var localFileIds = submissionFiles.Select(x => x.LocalFileId).ToList();

            var resultFiles = await inspectionRepo.GetResultFilesByLocalFileIdsAsync(localFileIds, ct);

            var damageResultFiles = await inspectionRepo.GetDamageResultFilesByLocalFileIdsAsync(localFileIds, ct);

            var resultFileLookup = resultFiles
                .Where(x => x.LocalFileId.HasValue)
                .ToDictionary(x => x.LocalFileId!.Value);

            var damageResultFileLookup = damageResultFiles
                .Where(x => x.LocalFileId.HasValue)
                .ToDictionary(x => x.LocalFileId!.Value);

            // =========================================================
            // 7. Validate File Mapping
            // =========================================================

            foreach (var submissionFile in submissionFiles)
            {
                switch (submissionFile.FileCategory)
                {
                    case InspectionFileCategory.SIGNATURE:
                    case InspectionFileCategory.VEHICLE_PHOTO:
                        break;

                    case InspectionFileCategory.INSPECTION_RESULT:
                        if (!resultFileLookup.ContainsKey(submissionFile.LocalFileId))
                            throw new BusinessException(
                                400,
                                "Data inspection result file tidak ditemukan.");
                        break;

                    case InspectionFileCategory.DAMAGE_RESULT:
                        if (!damageResultFileLookup.ContainsKey(submissionFile.LocalFileId))
                            throw new BusinessException(
                                400,
                                "Data damage result file tidak ditemukan.");
                        break;
                }
            }

            logger.LogInformation("[UPLOAD] Metadata validation passed. InspectionId: {InspectionId}, TotalFiles: {TotalFiles}", id, submissionFiles.Count);

            if (inspection.StatusId == InspectionStatus.SUBMITED)
            {
                var allRequestedFilesUploaded = submissionFiles.All(x => x.UploadStatus == "UPLOADED");

                if (!allRequestedFilesUploaded)
                {
                    throw new BusinessException(400,"Inspection sudah selesai dan tidak dapat menerima file baru.");
                }

                return new UploadInspectionFilesResponse
                {
                    TotalFiles = submissionFiles.Count,
                    SuccessCount = submissionFiles.Count,
                    FailedCount = 0,
                    Files = submissionFiles.Select(x =>
                        new UploadInspectionFileResultDto
                        {
                            ServerFileId = x.Id,
                            UploadStatus = "UPLOADED",
                            Message = "File sudah berhasil diupload."
                        }).ToList()
                };
            }

            var now = DateTime.UtcNow;

            // =========================================================
            // 8. Prepare Response
            // =========================================================

            var response = new UploadInspectionFilesResponse
            {
                TotalFiles = request.Files.Count
            };

            // =========================================================
            // 9. Process Each File
            // =========================================================

            foreach (var item in request.Files)
            {
                ct.ThrowIfCancellationRequested();

                var file = item.File!;
                var submissionFile = submissionFileLookup[item.ServerFileId];

                logger.LogInformation(
                    "[UPLOAD] Processing file. InspectionId: {InspectionId}, ServerFileId: {ServerFileId}, FileName: {FileName}, Category: {Category}, Size: {FileSize}",
                    id,
                    submissionFile.Id,
                    submissionFile.FileName,
                    submissionFile.FileCategory,
                    file.Length);

                var result = new UploadInspectionFileResultDto
                {
                    ServerFileId = submissionFile.Id
                };

                // -----------------------------------------------------
                // 9.1 Validate Submission File
                // -----------------------------------------------------

                if (submissionFile.InspectionId != id)
                    throw new BusinessException(400, "File tidak sesuai dengan inspection.");

                if (submissionFile.UploadStatus == "UPLOADED")
                {
                    logger.LogInformation(
                        "[UPLOAD] File already uploaded. ServerFileId: {ServerFileId}",
                        submissionFile.Id);

                    result.UploadStatus = "UPLOADED";
                    result.Message = "File sudah berhasil diupload.";

                    response.SuccessCount++;
                    response.Files.Add(result);

                    continue;
                }

                if (submissionFile.UploadStatus != "PENDING" &&
                    submissionFile.UploadStatus != "FAILED")
                {
                    throw new BusinessException(400, "Status upload file tidak valid.");
                }

                // -----------------------------------------------------
                // 9.2 Validate File Metadata
                // -----------------------------------------------------

                var extension = Path.GetExtension(submissionFile.FileName).ToLowerInvariant();

                string? validationMessage = null;

                logger.LogInformation(
                    "[UPLOAD] File validation. ServerFileId: {ServerFileId}, FileName: {FileName}, ActualContentType: {ActualContentType}, MetadataContentType: {MetadataContentType}, Extension: {Extension}, ActualSize: {ActualSize}, MetadataSize: {MetadataSize}",
                    submissionFile.Id,
                    file.FileName,
                    file.ContentType,
                    submissionFile.ContentType,
                    extension,
                    file.Length,
                    submissionFile.FileSize);

                if (file.Length <= 0)
                {
                    validationMessage = "File tidak boleh kosong.";
                }
                else if (file.Length != submissionFile.FileSize)
                {
                    validationMessage = "Ukuran file tidak sesuai dengan metadata.";
                }
                else if (extension != ".webp")
                {
                    validationMessage = "Format file harus WebP.";
                }
                else if (!string.Equals(
                    file.ContentType,
                    FileContentTypes.Webp,
                    StringComparison.OrdinalIgnoreCase))
                {
                    validationMessage = "Content type file harus image/webp.";
                }

                if (validationMessage is not null)
                {
                    logger.LogWarning(
                        "[UPLOAD] File validation failed. InspectionId: {InspectionId}, ServerFileId: {ServerFileId}, Reason: {Reason}",
                        id,
                        submissionFile.Id,
                        validationMessage);

                    submissionFile.UploadStatus = "FAILED";

                    await uow.SaveChangesAsync(ct);

                    result.UploadStatus = "FAILED";
                    result.Message = validationMessage;

                    response.FailedCount++;
                    response.Files.Add(result);

                    continue;
                }

                logger.LogInformation(
                    "[UPLOAD] File validation passed. ServerFileId: {ServerFileId}",
                    submissionFile.Id);

                // -----------------------------------------------------
                // 9.3 Prepare Object Storage
                // -----------------------------------------------------

                var objectKey = $"inspections/{id}/{now:yyyy/MM}/{submissionFile.Id}_{Guid.NewGuid():N}.webp";

                // Save current entity values for recovery

                var previousSubmissionObjectKey = submissionFile.ObjectKey;
                var previousSubmissionStatus = submissionFile.UploadStatus;
                var previousSubmissionUploadedAt = submissionFile.UploadedAt;

                var previousInspectionFileName = inspection.FileName;
                var previousInspectionStorageKey = inspection.StorageKey;
                var previousInspectionFileType = inspection.FileType;
                var previousInspectionFileSize = inspection.FileSize;

                var previousVehicleFileName = vehicle.FileName;
                var previousVehicleStorageKey = vehicle.StorageKey;
                var previousVehicleFileType = vehicle.FileType;
                var previousVehicleFileSize = vehicle.FileSize;

                var previousOrderStatusId = order.StatusId;
                var previousOrderUpdatedAt = order.UpdatedAt;
                var previousOrderUpdatedBy = order.UpdatedBy;
                var previousOrderUpdatedNote = order.UpdatedNote;

                resultFileLookup.TryGetValue(
                    submissionFile.LocalFileId,
                    out var resultFile);

                damageResultFileLookup.TryGetValue(
                    submissionFile.LocalFileId,
                    out var damageResultFile);

                var previousResultObjectKey = resultFile?.ObjectKey;
                var previousResultUploadedAt = resultFile?.UploadedAt;

                var previousDamageObjectKey = damageResultFile?.ObjectKey;
                var previousDamageUploadedAt = damageResultFile?.UploadedAt;

                var uploaded = false;

                try
                {
                    // -------------------------------------------------
                    // 9.4 Convert Image to WebP
                    // -------------------------------------------------

                    await using var fileStream = file.OpenReadStream();
                    var uploadedFileName = Path.GetFileName(file.FileName);
                    var uploadedContentType = FileContentTypes.Webp;
                    var uploadedFileSize = file.Length;

                    logger.LogInformation(
                        "[UPLOAD] Starting direct upload. InspectionId: {InspectionId}, ServerFileId: {ServerFileId}, FileName: {FileName}, Size: {Size}",
                        id,
                        submissionFile.Id,
                        uploadedFileName,
                        uploadedFileSize);

                    // -------------------------------------------------
                    // 9.5 Upload Object Storage
                    // -------------------------------------------------

                    if (fileStream.CanSeek)
                        fileStream.Position = 0;

                    await objectStorageService.UploadAsync(
                        fileStream,
                        objectKey,
                        uploadedContentType,
                        ct);

                    uploaded = true;

                    logger.LogInformation(
                        "[UPLOAD] Object Storage upload completed. ServerFileId: {ServerFileId}, ObjectKey: {ObjectKey}",
                        submissionFile.Id,
                        objectKey);

                    // -------------------------------------------------
                    // 9.6 Update Submission File
                    // -------------------------------------------------

                    submissionFile.ObjectKey = objectKey;
                    submissionFile.UploadStatus = "UPLOADED";
                    submissionFile.UploadedAt = now;

                    // -------------------------------------------------
                    // 9.7 Update Signature
                    // -------------------------------------------------

                    if (submissionFile.FileCategory == InspectionFileCategory.SIGNATURE)
                    {
                        inspection.FileName = uploadedFileName;
                        inspection.StorageKey = objectKey;
                        inspection.FileType = uploadedContentType;
                        inspection.FileSize = uploadedFileSize;
                    }

                    // -------------------------------------------------
                    // 9.8 Update Vehicle Photo
                    // -------------------------------------------------

                    if (submissionFile.FileCategory == InspectionFileCategory.VEHICLE_PHOTO)
                    {
                        vehicle.FileName = uploadedFileName;
                        vehicle.StorageKey = objectKey;
                        vehicle.FileType = uploadedContentType;
                        vehicle.FileSize = uploadedFileSize;
                    }

                    // -------------------------------------------------
                    // 9.9 Update Inspection Result File
                    // -------------------------------------------------

                    if (resultFile is not null)
                    {
                        resultFile.ObjectKey = objectKey;
                        resultFile.UploadedAt = now;
                    }

                    // -------------------------------------------------
                    // 9.10 Update Damage Result File
                    // -------------------------------------------------

                    if (damageResultFile is not null)
                    {
                        damageResultFile.ObjectKey = objectKey;
                        damageResultFile.UploadedAt = now;
                    }

                    // -------------------------------------------------
                    // 9.12 Save Database
                    // -------------------------------------------------

                    logger.LogInformation(
                        "[UPLOAD] Saving database changes. InspectionId: {InspectionId}, ServerFileId: {ServerFileId}",
                        id,
                        submissionFile.Id);

                    // -------------------------------------------------
                    // Finishing
                    // -------------------------------------------------

                    await uow.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "[UPLOAD] Database save completed. InspectionId: {InspectionId}, ServerFileId: {ServerFileId}",
                        id,
                        submissionFile.Id);

                    result.UploadStatus = "UPLOADED";
                    result.Message = "File berhasil diupload.";

                    response.SuccessCount++;
                }
                catch (OperationCanceledException)
                {
                    logger.LogWarning(
                        "[UPLOAD] Upload operation cancelled. InspectionId: {InspectionId}, ServerFileId: {ServerFileId}",
                        id,
                        submissionFile.Id);

                    if (uploaded)
                    {
                        try
                        {
                            await objectStorageService.DeleteAsync(
                                objectKey,
                                CancellationToken.None);

                            logger.LogInformation(
                                "[UPLOAD] Object Storage cleanup completed after cancellation. ObjectKey: {ObjectKey}",
                                objectKey);
                        }
                        catch (Exception cleanupEx)
                        {
                            logger.LogError(
                                cleanupEx,
                                "[UPLOAD] Object Storage cleanup failed after cancellation. ObjectKey: {ObjectKey}",
                                objectKey);
                        }
                    }

                    throw;
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "[UPLOAD] File processing failed. InspectionId: {InspectionId}, ServerFileId: {ServerFileId}, FileName: {FileName}",
                        id,
                        submissionFile.Id,
                        submissionFile.FileName);

                    // -------------------------------------------------
                    // 9.13 Cleanup Object Storage
                    // -------------------------------------------------

                    if (uploaded)
                    {
                        try
                        {
                            await objectStorageService.DeleteAsync(
                                objectKey,
                                CancellationToken.None);

                            logger.LogInformation(
                                "[UPLOAD] Object Storage cleanup completed. ObjectKey: {ObjectKey}",
                                objectKey);
                        }
                        catch (Exception cleanupEx)
                        {
                            logger.LogError(
                                cleanupEx,
                                "[UPLOAD] Object Storage cleanup failed. ObjectKey: {ObjectKey}",
                                objectKey);
                        }
                    }

                    // -------------------------------------------------
                    // 9.14 Restore Previous Entity Values
                    // -------------------------------------------------

                    submissionFile.ObjectKey = previousSubmissionObjectKey;
                    submissionFile.UploadStatus = "FAILED";
                    submissionFile.UploadedAt = previousSubmissionUploadedAt;

                    inspection.FileName = previousInspectionFileName;
                    inspection.StorageKey = previousInspectionStorageKey;
                    inspection.FileType = previousInspectionFileType;
                    inspection.FileSize = previousInspectionFileSize;

                    vehicle.FileName = previousVehicleFileName;
                    vehicle.StorageKey = previousVehicleStorageKey;
                    vehicle.FileType = previousVehicleFileType;
                    vehicle.FileSize = previousVehicleFileSize;

                    order.StatusId = previousOrderStatusId;
                    order.UpdatedAt = previousOrderUpdatedAt;
                    order.UpdatedBy = previousOrderUpdatedBy;
                    order.UpdatedNote = previousOrderUpdatedNote;

                    if (resultFile is not null)
                    {
                        resultFile.ObjectKey = previousResultObjectKey;
                        resultFile.UploadedAt = previousResultUploadedAt;
                    }

                    if (damageResultFile is not null)
                    {
                        damageResultFile.ObjectKey = previousDamageObjectKey;
                        damageResultFile.UploadedAt = previousDamageUploadedAt;
                    }

                    // -------------------------------------------------
                    // 9.15 Save Failed Status
                    // -------------------------------------------------

                    try
                    {
                        await uow.SaveChangesAsync(CancellationToken.None);

                        logger.LogInformation(
                            "[UPLOAD] Failed status saved. InspectionId: {InspectionId}, ServerFileId: {ServerFileId}",
                            id,
                            submissionFile.Id);
                    }
                    catch (Exception saveEx)
                    {
                        logger.LogError(
                            saveEx,
                            "[UPLOAD] Failed to save FAILED status. InspectionId: {InspectionId}, ServerFileId: {ServerFileId}",
                            id,
                            submissionFile.Id);
                    }

                    result.UploadStatus = "FAILED";
                    result.Message = "Upload file gagal. Silakan coba kembali.";

                    response.FailedCount++;
                }

                response.Files.Add(result);
            }

            var allFiles = await inspectionRepo.GetSubmissionFilesByInspectionIdAsync(id, ct);

            var allUploaded = allFiles.Count > 0 && allFiles.All(x => x.UploadStatus == "UPLOADED");

            activityRepo.Add(new ActivityLogEn
            {
                OrderId = order.Id,
                EntityId = inspection.Id,
                EntityTypeId = ActivityEntityType.INSPECTION,
                ActionCodeId = ActivityActionCode.INSP_SUBMIT_PHOTO,
                Description = "Inspector Submit Photos",
                ActorUsername = username,
                CreatedAt = now,
                Metadata = null
            });

            if (allUploaded)
            {
                inspection.StatusId = InspectionStatus.SUBMITED;
                inspection.UpdatedAt = now;
                inspection.UpdatedBy = username;
                inspection.UpdatedNote = "submited";

                inspectionRepo.AddHistory(new InspectionStatusHistoryEn
                {
                    InspectionId = inspection.Id,
                    FromStatusId = InspectionStatus.AWAITING_PHOTO,
                    ToStatusId = InspectionStatus.SUBMITED,
                    CreatedAt = now,
                    CreatedBy = username,
                    CreatedNote = "submited"
                });

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = order.Id,
                    OrderItemId = inspection.OrderItem.Id,
                    EntityId = inspection.Id,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_SUBMITTED,
                    Description = "Inspector Submitted",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = null
                });
            }
            else
            {
                inspection.StatusId = InspectionStatus.AWAITING_PHOTO;
                inspection.UpdatedAt = now;
                inspection.UpdatedBy = username;
                inspection.UpdatedNote = "photo not completed";
            }

            await uow.SaveChangesAsync(ct);

            logger.LogInformation(
                "[UPLOAD] Completed. InspectionId: {InspectionId}, TotalFiles: {TotalFiles}, SuccessCount: {SuccessCount}, FailedCount: {FailedCount}",
                id,
                response.TotalFiles,
                response.SuccessCount,
                response.FailedCount);

            return response;
        }
    }
}
