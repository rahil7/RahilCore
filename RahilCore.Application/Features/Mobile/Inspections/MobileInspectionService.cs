using RahilCore.Application.Abstractions.Persistence;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Common.Exceptions;
using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Request;
using RahilCore.Application.Features.Mobile.Inspections.Response;
using RahilCore.Domain.Entities.Inspections;

namespace RahilCore.Application.Features.Mobile.Inspections
{
    public sealed class MobileInspectionService(
            IUnitOfWork uow,
            IInspectionRepository inspectionRepo
        ) : IMobileInspectionService
    {
        public async Task<IReadOnlyList<MobileInspectionListDto>> GetInspections(string username, CancellationToken ct)
        {
            return await inspectionRepo.GetMobileInspections(username,ct);
        }

        public async Task<SubmitInspectionResponse> Submit(long id, long assignmentId, InspectionSubmitRequest request, string username,CancellationToken ct = default)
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
                throw new BusinessException(400, "Inspection tidak ditemukan.");

            if (inspection.OrderItem is null || inspection.OrderItem.Order is null)
                throw new BusinessException(400, "Data order inspection tidak ditemukan.");

            if (inspection.OrderItem.Vehicle is null)
                throw new BusinessException(400, "Data vehicle tidak ditemukan.");

            var order = inspection.OrderItem.Order;

            // =========================================================
            // 3. Validate Order
            // =========================================================

            if (order.StatusId != OrderStatus.INSPECTOR_ASSIGNED)
                throw new BusinessException(400, "Order tidak dalam status Inspector Assigned.");

            // =========================================================
            // 4. Validate Inspection Status
            // =========================================================

            if (inspection.StatusId == InspectionStatus.AWAITING_PHOTO)
                throw new BusinessException(400, "Inspection sudah disubmit. Silakan lanjutkan upload foto.");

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

            // =========================================================
            // 12. Validate All File Metadata
            // =========================================================

            var allFiles = new List<InspectionFileDto> { request.Signature };

            if (request.VehiclePhoto is not null)
            {
                allFiles.Add(request.VehiclePhoto);
            }

            allFiles.AddRange(itemPhotos);
            allFiles.AddRange(damagePhotos);

            if (allFiles.Any(x => x.LocalFileId == Guid.Empty))
                throw new BusinessException(400, "LocalFileId file tidak valid.");

            if (allFiles.Any(x => string.IsNullOrWhiteSpace(x.FileName)))
                throw new BusinessException(400, "Nama file wajib diisi.");

            if (allFiles.Any(x => string.IsNullOrWhiteSpace(x.ContentType)))
                throw new BusinessException(400, "Content type file tidak valid.");

            if (allFiles.Any(x => x.FileSize <= 0))
                throw new BusinessException(400, "Ukuran file tidak valid.");

            // =========================================================
            // 13. Validate Duplicate LocalFileId
            // =========================================================

            var localFileIds = allFiles
                .Select(x => x.LocalFileId)
                .ToList();

            if (localFileIds.Distinct().Count() != localFileIds.Count)
                throw new BusinessException(400, "Terdapat LocalFileId file yang duplikat.");

            // =========================================================
            // 14. Prepare Transaction
            // =========================================================


            var now = DateTime.UtcNow;
            var note = request.Note?.Trim();

            await uow.BeginTransactionAsync(ct);

            try
            {
                // 1. Update vehicle
                var vehicle = inspection.OrderItem.Vehicle!;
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

                if (request.VehiclePhoto is not null)
                {
                    vehicle.FileName = request.VehiclePhoto.FileName;
                    vehicle.FileType = request.VehiclePhoto.ContentType;
                    vehicle.FileSize = request.VehiclePhoto.FileSize;
                }

                vehicle.UpdatedAt = now;
                vehicle.UpdatedBy = username;
                vehicle.UpdatedNote = note;

                // 2. Update inspection
                inspection.StatusId = InspectionStatus.AWAITING_PHOTO;
                inspection.ClientSubmissionId = request.ClientSubmissionId;
                inspection.StartedAt = request.StartedAt;
                inspection.SubmittedAt = request.SubmittedAt;
                inspection.ReceivedAt = now;
                inspection.SubmittedBy = username;
                inspection.IsOptimal = request.IsOptimal;
                inspection.IsTestDrive = request.IsTestDrive;
                inspection.IsRepaint = request.IsRepaint;
                inspection.InspectionNote = request.Note?.Trim();

                // 3. Insert inspection results
                var results = request.Items.Select(item => new InspectionResultEn
                {
                    InspectionId = inspection.Id,
                    FormItemId = item.FormItemId,
                    Value = item.Value,
                    Note = item.Note?.Trim(),
                    CreatedAt = now,
                    CreatedBy = username
                }).ToList();

                inspectionRepo.AddResultRange(results, ct);

                // 4. Insert damage results
                var damageResults = new List<InspectionDamageResultEn>();
                if (request.DamageItems is not null && request.DamageItems.Count > 0)
                {
                    damageResults = request.DamageItems.Select(item => new InspectionDamageResultEn
                    {
                        InspectionId = inspection.Id,
                        FormItemId = item.FormItemId,
                        SourceType = item.SourceType,
                        NoteId = item.NoteId!.Value,
                        Note = item.Note?.Trim(),
                        CreatedAt = now,
                        CreatedBy = username
                    }).ToList();

                    inspectionRepo.AddDamageResultRange(damageResults, ct);
                }

                await uow.SaveChangesAsync(ct);

                // 5. Insert inspection result files
                var resultFiles = request.Items
                    .SelectMany(item =>
                    {
                        var result = results.First(x => x.FormItemId == item.FormItemId);

                        return (item.Photos ?? [])
                            .Select((photo, index) => new InspectionResultFileEn
                            {
                                ResultId = result.Id,
                                LocalFileId = photo.LocalFileId,
                                FileName = photo.FileName,
                                ContentType = photo.ContentType,
                                FileSize = photo.FileSize,
                                SortNo = index + 1,
                                CreatedAt = now,
                                CreatedBy = username
                            });
                    })
                    .ToList();

                if (resultFiles.Count > 0)
                {
                    inspectionRepo.AddResultFileRange(resultFiles, ct);
                }

                // 6. Insert damage result files
                if (request.DamageItems is not null && request.DamageItems.Count > 0)
                {
                    var damageFiles = request.DamageItems
                        .SelectMany(item =>
                        {
                            var damageResult = damageResults.First(x =>
                                x.FormItemId == item.FormItemId &&
                                x.SourceType == item.SourceType &&
                                x.NoteId == item.NoteId);

                            return (item.Photos ?? [])
                                .Select((photo, index) => new InspectionDamageResultFileEn
                                {
                                    ResultId = damageResult.Id,
                                    LocalFileId = photo.LocalFileId,
                                    FileName = photo.FileName,
                                    ContentType = photo.ContentType,
                                    FileSize = photo.FileSize,
                                    SortNo = index + 1,
                                    CreatedAt = now,
                                    CreatedBy = username
                                });
                        })
                        .ToList();

                    if (damageFiles.Count > 0)
                    {
                        inspectionRepo.AddDamageResultFileRange(damageFiles, ct);
                    }
                }


                // 7. Insert submission files
                var submissionFiles = new List<InspectionSubmissionFileEn>
                {
                    // Signature
                    new InspectionSubmissionFileEn
                    {
                        InspectionId = inspection.Id,
                        LocalFileId = request.Signature.LocalFileId,
                        FileCategory = InspectionFileCategory.SIGNATURE,
                        FileName = request.Signature.FileName,
                        ContentType = request.Signature.ContentType,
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
                        ContentType = request.VehiclePhoto.ContentType,
                        FileSize = request.VehiclePhoto.FileSize,
                        UploadStatus = "PENDING",
                        CreatedAt = now,
                        CreatedBy = username
                    });
                }

                // Inspection Result Photos
                foreach (var item in request.Items)
                {
                    if (item.Photos is null || item.Photos.Count == 0)
                        continue;

                    submissionFiles.AddRange(item.Photos.Select(photo =>
                        new InspectionSubmissionFileEn
                        {
                            InspectionId = inspection.Id,
                            LocalFileId = photo.LocalFileId,
                            FileCategory = InspectionFileCategory.INSPECTION_RESULT,
                            FileName = photo.FileName,
                            ContentType = photo.ContentType,
                            FileSize = photo.FileSize,
                            UploadStatus = "PENDING",
                            CreatedAt = now,
                            CreatedBy = username
                        }));
                }

                // Damage Result Photos
                if (request.DamageItems is not null)
                {
                    foreach (var item in request.DamageItems)
                    {
                        if (item.Photos is null || item.Photos.Count == 0)
                            continue;

                        submissionFiles.AddRange(item.Photos.Select(photo =>
                            new InspectionSubmissionFileEn
                            {
                                InspectionId = inspection.Id,
                                LocalFileId = photo.LocalFileId,
                                FileCategory = InspectionFileCategory.DAMAGE_RESULT,
                                FileName = photo.FileName,
                                ContentType = photo.ContentType,
                                FileSize = photo.FileSize,
                                UploadStatus = "PENDING",
                                CreatedAt = now,
                                CreatedBy = username
                            }));
                    }
                }

                if (submissionFiles.Count > 0)
                {
                    inspectionRepo.AddSubmissionFileRange(submissionFiles, ct);
                }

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
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

    }
}
