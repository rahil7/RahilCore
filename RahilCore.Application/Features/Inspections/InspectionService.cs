using Microsoft.AspNetCore.Identity.Data;
using RahilCore.Application.Abstractions.Persistence;
using RahilCore.Application.Abstractions.Storage;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Common.Exceptions;
using RahilCore.Application.Common.Helpers;
using RahilCore.Application.Features.Customers;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Inspections.Queries;
using RahilCore.Application.Features.Inspections.Request;
using RahilCore.Application.Features.MasterParameters;
using RahilCore.Application.Features.Orders;
using RahilCore.Application.Features.Users;
using RahilCore.Application.Features.Vehicles;
using RahilCore.Domain.Entities;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.MasterData;
using System.Text.Json;

namespace RahilCore.Application.Features.Inspections
{
    public class InspectionService(
            IInspectionRepository inspectionRepo,
            IOrderRepository orderRepo,
            IUserRepository userRepo,
            IMasterParameterRepository masterParamRepo,
            IVehicleRepository vehicleRepo,
            IObjectStorageService objectStorageService,
            IUnitOfWork uow,
            IActivityRepository activityRepo
        ) : IInspectionService
    {
        // options
        public async Task<InspectionFilterOptions?> GetFilterOptions(CancellationToken ct = default)
        {
            var customerTypes = await masterParamRepo
                .GetFilterOptionsAsync(MasterParameterTypes.CUST_TYPE, ct);

            var inspectionStatus = await masterParamRepo
                .GetFilterOptionsAsync(MasterParameterTypes.INSPECTION_STATUS, ct);

            var inspectorLookup = await userRepo.GetInspectorLookup(ct);

            var searchFields = InspectionQueryMetadata.Fields
                .Where(x => x.CanSearch)
                .Select(x => new QueryFieldOptionDto
                {
                    Value = x.Field,
                    Label = x.Label
                })
                .ToList();

            var sortFields = InspectionQueryMetadata.Fields
                .Where(x => x.CanSort)
                .Select(x => new QueryFieldOptionDto
                {
                    Value = x.Field,
                    Label = x.Label
                })
                .ToList();

            return new InspectionFilterOptions
            {
                CustomerTypes = customerTypes,
                InspectionStatus = inspectionStatus,
                Inspectors = inspectorLookup,
                SearchFields = searchFields,
                SortFields = sortFields
            };
        }
        
        public async Task<TireOptions?> GetTierOptions(CancellationToken ct = default)
        {
            var velgTypes = await masterParamRepo
                .GetFilterOptionsAsync(MasterParameterTypes.VELG_TYPE, ct);

            var tierBrands = await masterParamRepo.GetFilterTireBrands(ct);

            return new TireOptions
            {
                VelgTypes = velgTypes,
                TierBrands = tierBrands
            };
        }
        
        public async Task<DamageOptions?> GetDamageOptions(CancellationToken ct = default)
        {
            var DamageAreas = await masterParamRepo
                .GetFilterOptionsAsync(MasterParameterTypes.DAMAGE_AREA, ct);

            var DamageNotes = await inspectionRepo.GetDamageNotes(ct);

            return new DamageOptions
            {
                DamageAreas = DamageAreas,
                DamageNotes = DamageNotes
            };
        }
        
        public async Task<IReadOnlyList<FilterOptionDto>> GetDamageAreaItems(long id,long areaId, CancellationToken ct = default)
        {
            return await inspectionRepo.GetDamageAreaItems(id, areaId, ct);
        }


        // queries
        public async Task<(IReadOnlyList<InspectionListDto> items, int totalItems)> GetPagedAsync(InspectionListQuery query, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            query.Page = Math.Max(1, query.Page);
            query.PageSize = Math.Clamp(query.PageSize, 1, 100);

            query.SearchBy = string.IsNullOrWhiteSpace(query.SearchBy)
                ? null
                : query.SearchBy.Trim();

            query.SearchKey = string.IsNullOrWhiteSpace(query.SearchKey)
                ? null
                : query.SearchKey.Trim();

            query.SortBy = string.IsNullOrWhiteSpace(query.SortBy)
                ? InspectionQueryMetadata.DefaultSortBy
                : query.SortBy.Trim();

            query.SortDirection = string.IsNullOrWhiteSpace(query.SortDirection)
                ? InspectionQueryMetadata.DefaultSortDirection
                : string.Equals(query.SortDirection, "asc", StringComparison.OrdinalIgnoreCase)
                    ? "asc"
                    : "desc";

            if (query.SearchBy is not null &&
                !InspectionQueryMetadata.CanSearch(query.SearchBy))
            {
                throw new BusinessException(400, $"Field '{query.SearchBy}' is not allowed for searching.");
            }

            if (!InspectionQueryMetadata.CanSort(query.SortBy))
            {
                throw new BusinessException(400, $"Field '{query.SortBy}' is not allowed for sorting.");
            }

            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta")));

            query.ScheduleFrom ??= today;
            query.ScheduleTo ??= today;

            if (query.ScheduleFrom > query.ScheduleTo)
            {
                throw new BusinessException(400, "CreatedFrom cannot be later than CreatedTo.");
            }

            query.StatusIds = query.StatusIds?.Where(x => x > 0).Distinct().ToList();

            query.CustTypeIds = query.CustTypeIds?.Where(x => x > 0).Distinct().ToList();

            query.Inspectors = query.Inspectors?
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            return await inspectionRepo.GetPagedAsync(query, ct);
        }

        public async Task<InspectionDetailDto?> GetDetail(long id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                return null;
            }

            var inspection = await inspectionRepo.GetDetail(id, ct);

            if (
                    inspection is null ||
                    inspection.OrderItem is null ||
                    inspection.OrderItem.Order is null ||
                    inspection.OrderItem.Vehicle is null ||
                    inspection.OrderItem.InspectionForm is null ||
                    inspection.OrderItem.Order.Customer is null
                )
            {
                return null;
            }

            var assignment = await orderRepo.GetOrderAssignment(inspection.OrderItem.OrderId, ct);

            var histories = await inspectionRepo.GetHistories(inspection.Id, ct);

            var customer = inspection.OrderItem.Order.Customer;
            var inspectionCustomer = new BaseCustomerDto
            {
                CustomerCode = customer.CustCode,
                CustomerName = customer.CustName,
                CustomerTypeId = customer.CustTypeId,
                CustomerType = customer.CustType!.ParamName!,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
            };

            var vehicle = inspection.OrderItem.Vehicle;

            var inspectionVehicle = new InspectionVehicleDto
            {
                VehicleId = vehicle.Id,
                PlateNo = vehicle.PlateNo,
                Vin = vehicle.Vin,
                EngineNo = vehicle.EngineNo,
                EngineCapacity = vehicle.EngineCapacity,
                TaxExpiryDate = vehicle.TaxExpiryDate,
                Odometer = vehicle.Odometer,
                FirstOwnership = vehicle.FirstOwnership,
                YearOfManufacture = vehicle.YearOfManufacture,

                BrandId = vehicle.BrandId,
                Brand = vehicle.Brand?.Name,

                ModelId = vehicle.ModelId,
                Model = vehicle.Model?.Name,

                VariantId = vehicle.VariantId,
                Variant = vehicle.Variant?.Name,

                ExteriorColorId = vehicle.ExteriorColorId,
                ExteriorColor = vehicle.ExteriorColor?.Name,

                BodyTypeId = vehicle.BodyTypeId,
                BodyType = vehicle.BodyType?.ParamName,

                InteriorColorId = vehicle.InteriorColorId,
                InteriorColor = vehicle.InteriorColor?.Name,

                FuelTypeId = vehicle.FuelTypeId,
                FuelType = vehicle.FuelType?.ParamName,

                TransmissionId = vehicle.TransmissionId,
                Transmission = vehicle.Transmission?.ParamName,

                OwnershipTypeId = vehicle.OwnershipTypeId,
                OwnershipType = vehicle.OwnershipType?.ParamName,

                InteriorMaterialId = vehicle.InteriorMaterialId,
                InteriorMaterial = vehicle.InteriorMaterial?.ParamName
            };

            return new InspectionDetailDto
            {
                InspectionId = inspection.Id,
                InspectionNo = inspection.InspectionNo,
                OrderId = inspection.OrderItem.OrderId,
                OrderNo = inspection.OrderItem.Order.OrderNo,
                StatusId = inspection.StatusId,
                StatusName = inspection.Status!.ParamName!,
                PicName = inspection.OrderItem.Order.PicName,
                PicPhone = inspection.OrderItem.Order.PicPhone,
                InspectionFormId = inspection.OrderItem.InspectionFormId,
                InspectionFormName = inspection.OrderItem.InspectionForm.Name,
                ScheduleAt = inspection.OrderItem.Order.ScheduleAt,
                SubmittedAt = inspection.SubmittedAt,
                CreatedAt = inspection.CreatedAt,
                CreatedBy = inspection.CreatedBy,
                CreatedNote = inspection.CreatedNote,
                LastActivityAt = inspection.UpdatedAt ?? inspection.CreatedAt,
                LastActivityBy = inspection.UpdatedBy ?? inspection.CreatedBy ?? string.Empty,
                LastActivityNote = inspection.UpdatedNote ?? inspection.CreatedNote,
                Assignment = assignment,
                Histories = histories,
                Customer = inspectionCustomer,
                Vehicle = inspectionVehicle,
                Score = new InspectionScoreDto
                {
                    CurrentGrade = inspection.CurrentGrade,
                    ScoredAt = inspection.ScoredAt,
                    ScoredBy = inspection.ScoredBy,
                    ScoredNote = inspection.ScoredNote,
                    ApprovedBy = inspection.ApprovedBy,
                    ApprovedAt = inspection.ApprovedAt,
                    ApprovalNote = inspection.ApprovalNote
                }
            };
        }

        public async Task<InspectionScroingDetailDto?> GetScoring(long id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                return null;
            }

            InspectionEn? inspection = await inspectionRepo.GetScoring(id, ct);

            if (
                    inspection is null ||
                    inspection.OrderItem is null ||
                    inspection.OrderItem.Order is null ||
                    inspection.OrderItem.Vehicle is null ||
                    inspection.OrderItem.InspectionForm is null
                )
            {
                return null;
            }

            var vehicle = inspection.OrderItem.Vehicle;

            var inspectionVehicle = new BaseVehicleDto
            {
                VehicleId = vehicle.Id,
                PlateNo = vehicle.PlateNo,
                Vin = vehicle.Vin,
                EngineNo = vehicle.EngineNo,
                EngineCapacity = vehicle.EngineCapacity,
                YearOfManufacture = vehicle.YearOfManufacture,
                TaxExpiryDate = vehicle.TaxExpiryDate,
                Odometer = vehicle.Odometer,
                FirstOwnership = vehicle.FirstOwnership,
                Brand = vehicle.Brand?.Name,
                Model = vehicle.Model?.Name,
                Variant = vehicle.Variant?.Name,
                ExteriorColor = vehicle.ExteriorColor?.Name,
                BodyType = vehicle.BodyType?.ParamName,
                InteriorColor = vehicle.InteriorColor?.Name,
                FuelType = vehicle.FuelType?.ParamName,
                Transmission = vehicle.Transmission?.ParamName,
                OwnershipType = vehicle.OwnershipType?.ParamName,
            };

            return new InspectionScroingDetailDto
            {
                InspectionId = inspection.Id,
                InspectionNo = inspection.InspectionNo,
                OrderId = inspection.OrderItem.OrderId,
                OrderNo = inspection.OrderItem.Order.OrderNo,
                StatusId = inspection.StatusId,
                StatusName = inspection.Status?.ParamName ?? string.Empty,
                IsOptimal = inspection.IsOptimal ?? false,
                IsRepaint = inspection.IsRepaint ?? false,
                InspectionNote = inspection.InspectionNote,
                ScoredAt = inspection.ScoredAt,
                ScoredBy = inspection.ScoredBy,
                ScoredNote = inspection.ScoredNote,
                CurrentScore = inspection.CurrentScore,
                CurrentGrade = inspection.CurrentGrade,
                InteriorGrade = inspection.InteriorGrade,
                ExteriorGrade = inspection.ExteriorGrade,
                EngineGrade = inspection.EngineGrade,
                ApprovedAt = inspection.ApprovedAt,
                ApprovedBy = inspection.ApprovedBy,
                ApprovalNote = inspection.ApprovalNote,
                RptHasGenerate = inspection.RptHasGenerate ?? false,
                ReportNote = inspection.RptNote,
                Vehicle = inspectionVehicle
            };
        }

        public async Task<FileAccessDto> GetVehicleImage(long vehicleId, CancellationToken ct = default)
        {
            var vehicle = await vehicleRepo.GetByIdAsync(vehicleId, ct);

            if (vehicle is null)
                throw new BusinessException(404, "Vehicle not found.");

            if (string.IsNullOrWhiteSpace(vehicle.StorageKey))
                throw new BusinessException(404, "Vehicle proof not found.");

            var url = await objectStorageService.GetPresignedUrlAsync(vehicle.StorageKey, 15);

            return new FileAccessDto(
                Url: url,
                FileName: vehicle.FileName!,
                FileType: vehicle.FileType!,
                FileSize: vehicle.FileSize!.Value
            );
        }

        public async Task<InspectionScoringResultDto?> GetScoringResults(long id, CancellationToken ct = default)
        {
            IReadOnlyList<MasterInspectionFormItemEn> items = await inspectionRepo.GetItemScoring(id, ct);

            if (items.Count <= 0)
            {
                return null;
            }

            var inspectionGroup = items
                .GroupBy(x => new
                {
                    x.GroupId,
                    GroupName = x.Group!.Name,
                    x.Group!.SortNo,
                })
                .Select(group => new InspectionScoringGroupDto
                {
                    Id = group.Key.GroupId,
                    Name = group.Key.GroupName,
                    SortNo = group.Key.SortNo,

                    Sections = group
                        .GroupBy(x => new
                        {
                            x.SectionId,
                            SectionName = x.Section!.Name,
                            x.Section!.SortNo,
                        })
                        .Select(section => new InspectionScoringSectionDto
                        {
                            Id = section.Key.SectionId,
                            Name = section.Key.SectionName,
                            SortNo = section.Key.SortNo,

                            Subsections = section
                                .GroupBy(x => new
                                {
                                    x.SubsectionId,
                                    SubsectionName = x.Subsection!.Name,
                                    x.Subsection.SortNo
                                })
                                .Select(subsection => new InspectionScoringSubsectionDto
                                {
                                    Id = subsection.Key.SubsectionId,
                                    Name = subsection.Key.SubsectionName,
                                    SortNo = subsection.Key.SortNo,

                                    Items = subsection.Select(x =>
                                    {
                                        var result = x.Results.FirstOrDefault();

                                        return new InspectionItemDto
                                        {
                                            Id = x.ItemId,
                                            Name = x.Item!.Name,
                                            InputType = x.InputType,
                                            Options = string.IsNullOrWhiteSpace(x.Options)
                                                ? []
                                                : JsonSerializer.Deserialize<IReadOnlyList<InspectionItemOptionDto>>(x.Options) ?? [],
                                            IsRequired = x.IsRequired,
                                            IsRequiredPhoto = x.IsRequiredPhoto,
                                            HavePhoto = x.HavePhoto,
                                            HaveNote = x.HaveNote,
                                            IsDamaged = x.IsDamaged,
                                            SortNo = x.ItemSortNo,
                                            Value = result?.Value,
                                            ResultId = result?.Id,
                                            Note = result?.Note,
                                            Photos = result?.Files
                                                .OrderBy(f => f.SortNo)
                                                .Select(f => new InspectionScoringPhotoDto
                                                {
                                                    Id = f.Id,
                                                    FileName = f.FileName,
                                                    ContentType = f.ContentType,
                                                    FileSize = f.FileSize
                                                })
                                                .ToList() ?? []
                                        };
                                    })
                                        .ToList()
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .ToList();

            return new InspectionScoringResultDto { InspectionGroup = inspectionGroup };
        }

        public async Task<IReadOnlyList<FileAccessDto>?> GetScoringPhotos(long id, long resultId, CancellationToken ct)
        {
            var inspectionFiles = await inspectionRepo.GetResultFiles(id, resultId, ct);

            if (inspectionFiles.Count == 0)
                return [];

            var photos = new List<FileAccessDto>();

            foreach (var file in inspectionFiles)
            {
                if (string.IsNullOrWhiteSpace(file.ObjectKey))
                    continue;

                var url = await objectStorageService.GetPresignedUrlAsync(file.ObjectKey, 15);

                photos.Add(new FileAccessDto(
                    Url: url,
                    FileName: file.FileName,
                    FileType: file.ContentType ?? FileContentTypes.Webp,
                    FileSize: file.FileSize
                ));
            }

            return photos;
        }

        public async Task<IReadOnlyList<InspectionScoringDamageDto>?> GetScoringDamages(long id, CancellationToken ct)
        {
            var damages = await inspectionRepo.GetDamageResults(id, ct);

            var result = new List<InspectionScoringDamageDto>();

            foreach (var damage in damages)
            {
                var photos = new List<FileAccessDto>();

                foreach (var file in damage.Files.OrderBy(x => x.SortNo))
                {
                    if (string.IsNullOrWhiteSpace(file.ObjectKey))
                        continue;

                    var url = await objectStorageService.GetPresignedUrlAsync(file.ObjectKey, 15);

                    photos.Add(new FileAccessDto(
                        Url: url,
                        FileName: file.FileName,
                        FileType: file.ContentType ?? FileContentTypes.Webp,
                        FileSize: file.FileSize
                    ));
                }

                result.Add(new InspectionScoringDamageDto
                {
                    Id = damage.Id,
                    InspectionId = damage.InspectionId,
                    FormItemId = damage.FormItemId,
                    FormItemName = damage.FormItem?.Item?.Name,
                    SourceType = damage.SourceType,
                    DamageAreaId = damage.FormItem?.Item?.DamageAreaId,
                    DamageAreaName = damage.FormItem?.Item?.DamageArea?.ParamName,
                    NoteId = damage.NoteId,
                    NoteName = string.Concat(damage.NoteName?.Name,
                            damage.NoteName?.SizeCode is { Length: > 0 } code
                            ? $" ({code[..Math.Min(3, code.Length)]})"
                            : string.Empty
                        ),
                    Note = damage.Note,
                    Photos = photos,
                    IsActive = damage.IsActive
                });
            }

            return result;
        }

        public async Task StartScoring(long id, string username, CancellationToken ct = default)
        {
            await uow.BeginTransactionAsync(ct);

            try
            {
                // Lock insp
                var insp = await inspectionRepo.GetInspForUpdate(id, ct);

                if (insp is null)
                {
                    throw new BusinessException(404, "Inspection tidak ditemukan.");
                }

                if (insp.OrderItem is null)
                {
                    throw new BusinessException(404, "Data order item insp tidak ditemukan.");
                }

                if (!InspectionStatus.AllowedStartScoring.Contains(insp.StatusId))
                {
                    throw new BusinessException(409, "Inspection status sudah tidak bisa start scoring.");
                }

                var fromStatusId = insp.StatusId;
                var now = DateTime.UtcNow;

                // Create new scoring round
                await inspectionRepo.CreateScoring(insp.Id, username, ct);

                // Update insp status
                insp.StatusId = InspectionStatus.UNDER_SCORING;
                insp.UpdatedAt = now;
                insp.UpdatedBy = username;
                insp.UpdatedNote = "start scoring";

                // Insert status history
                inspectionRepo.AddHistory(new InspectionStatusHistoryEn
                {
                    InspectionId = insp.Id,
                    FromStatusId = fromStatusId,
                    ToStatusId = InspectionStatus.UNDER_SCORING,
                    CreatedAt = now,
                    CreatedBy = username,
                    CreatedNote = "Start scoring"
                });

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = insp.OrderItem.OrderId,
                    OrderItemId = insp.OrderItem.Id,
                    EntityId = insp.Id,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_START_SCORING,
                    Description = "Start scoring",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = null
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        public async Task SubmitScoring(long id, InspectionSubmitScoringRequest request, string username, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            await uow.BeginTransactionAsync(ct);

            try
            {
                // Lock insp
                var insp = await inspectionRepo.GetInspForUpdate(id, ct);

                if (insp is null)
                {
                    throw new BusinessException(404, "Inspection tidak ditemukan.");
                }

                if (insp.OrderItem is null)
                {
                    throw new BusinessException(404, "Data order item insp tidak ditemukan.");
                }

                // Validate insp status
                if (!InspectionStatus.AllowedSubmitScoring.Contains(insp.StatusId))
                {
                    throw new BusinessException(409, "Inspection status sudah tidak bisa submit scoring.");
                }

                // Get active scoring round
                var scoring = await inspectionRepo.GetActiveScoring(insp.Id, ct);

                if (scoring is null)
                {
                    throw new BusinessException(404, "Scoring tidak ditemukan.");
                }

                var fromStatusId = insp.StatusId;
                var now = DateTime.UtcNow;
                var note = request.Note.Trim();

                // Update scoring round
                scoring.StatusId = InspectionStatus.AWAITING_APPROVAL;
                scoring.Grade = request.Grade;
                scoring.InteriorGrade = request.InteriorGrade;
                scoring.ExteriorGrade = request.ExteriorGrade;
                scoring.EngineGrade = request.EngineGrade;
                scoring.ScoredBy = username;
                scoring.ScoredAt = now;
                scoring.ScoredNote = note;

                // Update insp snapshot
                insp.StatusId = InspectionStatus.AWAITING_APPROVAL;
                insp.CurrentGrade = request.Grade;
                insp.InteriorGrade = request.InteriorGrade;
                insp.ExteriorGrade = request.ExteriorGrade;
                insp.EngineGrade = request.EngineGrade;
                insp.RptNote = request.ReportNote;
                insp.IsFloodFree = request.IsFloodFree;
                insp.IsMajorAccidentFree = request.IsMajorAccidentFree;
                insp.ScoredBy = username;
                insp.ScoredAt = now;
                insp.ScoredNote = note;
                insp.UpdatedAt = now;
                insp.UpdatedBy = username;
                insp.UpdatedNote = note;

                insp.HaveSertificate = (request.IsFloodFree && request.IsMajorAccidentFree);
                insp.RptHasGenerate = false;
                insp.RptGeneratedAt = null;
                insp.RptGeneratedBy = null;

                // Insert status history
                inspectionRepo.AddHistory(new InspectionStatusHistoryEn
                {
                    InspectionId = insp.Id,
                    FromStatusId = fromStatusId,
                    ToStatusId = InspectionStatus.AWAITING_APPROVAL,
                    CreatedAt = now,
                    CreatedBy = username,
                    CreatedNote = note
                });

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = insp.OrderItem.OrderId,
                    OrderItemId = insp.OrderItem.Id,
                    EntityId = insp.Id,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_SUBMIT_SCORING,
                    Description = "Submit scoring",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = null
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        public async Task ApprovalScoring(long id, InspectionApprovalScoringRequest request, string username, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            await uow.BeginTransactionAsync(ct);

            var publishedKeys = new List<string>();

            try
            {
                // Lock insp
                var insp = await inspectionRepo.GetInspForUpdate(id, ct);

                if (insp is null)
                    throw new BusinessException(404, "Inspection tidak ditemukan.");

                if (insp.OrderItem is null)
                    throw new BusinessException(404, "Data order item insp tidak ditemukan.");

                // Validate insp status
                if (insp.StatusId != InspectionStatus.AWAITING_APPROVAL)
                    throw new BusinessException(409, "Inspection status sudah tidak bisa di-approve.");

                // Get scoring waiting for approval
                var scoring = await inspectionRepo.GetPendingApprovalScoring(insp.Id, ct);

                if (scoring is null)
                    throw new BusinessException(404, "Scoring tidak ditemukan.");

                if (insp.RptHasGenerate != true)
                    throw new BusinessException(409, "Silahkan lakukan preview sebelum approval.");

                if (string.IsNullOrWhiteSpace(insp.RptStorageKeyInt))
                    throw new BusinessException(409, "Inspection report belum tersedia.");

                var now = DateTime.UtcNow;
                var note = request.Note.Trim();

                // 1. Copy Inspection Report: internal -> publish
                var reportPublishKey = insp.RptStorageKeyInt.Replace("/internal/", "/publish/", StringComparison.Ordinal);

                await objectStorageService.CopyAsync(insp.RptStorageKeyInt, reportPublishKey, ct);

                publishedKeys.Add(reportPublishKey);

                // 2. Copy Certificate if available
                if (!string.IsNullOrWhiteSpace(insp.CrtStorageKeyInt))
                {
                    var certificatePublishKey = insp.CrtStorageKeyInt.Replace("/internal/", "/publish/", StringComparison.Ordinal);

                    await objectStorageService.CopyAsync(insp.CrtStorageKeyInt, certificatePublishKey, ct);

                    publishedKeys.Add(certificatePublishKey);
                }

                // 3. Update scoring round
                scoring.StatusId = InspectionStatus.APPROVED;
                scoring.ApprovedBy = username;
                scoring.ApprovedAt = now;
                scoring.ApprovalNote = note;

                // 4. Update insp snapshot
                var fromStatusId = insp.StatusId;

                insp.StatusId = InspectionStatus.APPROVED;
                insp.ApprovedBy = username;
                insp.ApprovedAt = now;
                insp.ApprovalNote = note;
                insp.UpdatedAt = now;
                insp.UpdatedBy = username;
                insp.UpdatedNote = note;

                // 5. Insert status history
                inspectionRepo.AddHistory(new InspectionStatusHistoryEn
                {
                    InspectionId = insp.Id,
                    FromStatusId = fromStatusId,
                    ToStatusId = InspectionStatus.APPROVED,
                    CreatedAt = now,
                    CreatedBy = username,
                    CreatedNote = note
                });

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = insp.OrderItem.OrderId,
                    OrderItemId = insp.OrderItem.Id,
                    EntityId = insp.Id,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_APPROVED_SCORING,
                    Description = "Approved Score",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = null
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);

                // Cleanup published files if approval fails
                foreach (var key in publishedKeys)
                {
                    try
                    {
                        await objectStorageService.DeleteAsync(
                            key,
                            CancellationToken.None);
                    }
                    catch (Exception)
                    {
                        // Log cleanup failure.
                    }
                }

                throw;
            }
        }

        public async Task RejectScoring(long id, InspectionApprovalScoringRequest request, string username, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            await uow.BeginTransactionAsync(ct);

            try
            {
                // Lock insp
                var insp = await inspectionRepo.GetInspForUpdate(id, ct);

                if (insp is null)
                {
                    throw new BusinessException(404, "Inspection tidak ditemukan.");
                }

                if (insp.OrderItem is null)
                    throw new BusinessException(404, "Data order item insp tidak ditemukan.");

                // Validate insp status
                if (insp.StatusId != InspectionStatus.AWAITING_APPROVAL)
                {
                    throw new BusinessException(409, "Inspection status sudah tidak bisa di reject.");
                }

                // Get scoring waiting for approval
                var scoring = await inspectionRepo.GetPendingApprovalScoring(insp.Id, ct);

                if (scoring is null)
                {
                    throw new BusinessException(404, "Scoring tidak ditemukan.");
                }

                var fromStatusId = insp.StatusId;
                var now = DateTime.UtcNow;
                var note = request.Note.Trim();

                // Update scoring round
                scoring.StatusId = InspectionStatus.REJECTED;
                scoring.ApprovedBy = username;
                scoring.ApprovedAt = now;
                scoring.ApprovalNote = note;

                // Update insp snapshot
                insp.StatusId = InspectionStatus.REJECTED;
                insp.ApprovedBy = username;
                insp.ApprovedAt = now;
                insp.ApprovalNote = note;
                insp.UpdatedAt = now;
                insp.UpdatedBy = username;
                insp.UpdatedNote = note;

                // Insert status history
                inspectionRepo.AddHistory(new InspectionStatusHistoryEn
                {
                    InspectionId = insp.Id,
                    FromStatusId = fromStatusId,
                    ToStatusId = InspectionStatus.REJECTED,
                    CreatedAt = now,
                    CreatedBy = username,
                    CreatedNote = note
                });

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = insp.OrderItem.OrderId,
                    OrderItemId = insp.OrderItem.Id,
                    EntityId = insp.Id,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_REJECTED_SCORING,
                    Description = "Reject Score",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = null
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        public async Task ItemUpdate(long id, long itemId, string username, InspectionItemUpdateRequest request, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            await uow.BeginTransactionAsync(ct);

            try
            {
                var item = await inspectionRepo.GetInspItemForUpdate(id, itemId, ct);

                if (item is null)
                    throw new BusinessException(404, "Item tidak ditemukan.");

                if (item.Inspection is null)
                    throw new BusinessException(404, "Inspection tidak ditemukan.");

                if (item.Inspection.OrderItem is null)
                    throw new BusinessException(404, "Data order tidak ditemukan.");

                if (item.Inspection.StatusId != InspectionStatus.UNDER_SCORING)
                    throw new BusinessException(409, "Inspection sudah tidak bisa di edit.");

                var now = DateTime.UtcNow;
                var note = request.Note?.Trim();

                item.Inspection.UpdatedAt = now;
                item.Inspection.UpdatedBy = username;
                item.Inspection.UpdatedNote = note;

                item.UpdatedAt = now;
                item.UpdatedNote = note;
                item.UpdatedBy = username;
                item.Value = request.Value;
                item.Note = note;

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = item.Inspection.OrderItem.OrderId,
                    OrderItemId = item.Inspection.OrderItem.Id,
                    EntityId = item.InspectionId,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_ITEM_UPDATE,
                    Description = "Item updated",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = JsonSerializer.Serialize(new
                    {
                        ResultId = itemId
                    })
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        public async Task TireUpdate(long id, string username, InspectionTireRequest request, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (request.Items is null || request.Items.Count == 0)
                throw new BusinessException(400, "Data item ban tidak boleh kosong.");

            if (request.Items.Any(x => x.ResultId <= 0))
                throw new BusinessException(400, "Result ID tidak valid.");

            if (request.Items.Select(x => x.ResultId).Distinct().Count() != request.Items.Count)
                throw new BusinessException(400, "Terdapat Result ID duplikat.");

            if (request.Items.Any(x => x.Request is null))
                throw new BusinessException(400, "Request item tidak valid.");

            await uow.BeginTransactionAsync(ct);

            try
            {
                var items = new List<InspectionResultEn>();

                // Validate all items first
                foreach (var detail in request.Items)
                {
                    var item = await inspectionRepo.GetInspItemForUpdate(id, detail.ResultId, ct);

                    if (item is null)
                        throw new BusinessException(404, "Item tidak ditemukan.");

                    if (item.Inspection is null)
                        throw new BusinessException(404, "Inspection tidak ditemukan.");

                    if (item.Inspection.OrderItem is null)
                        throw new BusinessException(404, "Data order tidak ditemukan.");

                    if (item.Inspection.StatusId != InspectionStatus.UNDER_SCORING)
                        throw new BusinessException(409, "Inspection sudah tidak bisa di edit.");

                    items.Add(item);
                }

                var now = DateTime.UtcNow;

                // Update all items
                foreach (var detail in request.Items)
                {
                    var item = items.First(x => x.Id == detail.ResultId);
                    var note = detail.Request.Note?.Trim();

                    item.UpdatedAt = now;
                    item.UpdatedNote = note;
                    item.UpdatedBy = username;
                    item.Value = detail.Request.Value;
                    item.Note = note;
                }

                // Update inspection once
                var inspection = items[0].Inspection!;

                inspection.UpdatedAt = now;
                inspection.UpdatedBy = username;
                inspection.UpdatedNote = "Tire items updated";

                // Create activity log
                var firstItem = items[0];

                var metadata = JsonSerializer.Serialize(new
                {
                    ResultIds = request.Items
                        .Select(x => x.ResultId)
                        .ToList()
                });

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = firstItem.Inspection!.OrderItem!.OrderId,
                    OrderItemId = firstItem.Inspection.OrderItem.Id,
                    EntityId = firstItem.Inspection.Id,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_ITEM_UPDATE,
                    Description = "Tire items updated",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = metadata
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        public async Task ItemPhotoUpdate(long id, string username, long itemId, InspectionPhotoUpdateRequest request, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            await uow.BeginTransactionAsync(ct);

            try
            {
                var item = await inspectionRepo.GetInspItemPhotoForUpdate(
                    id, itemId, ct);

                if (item is null)
                    throw new BusinessException(404, "Item tidak ditemukan.");

                var file = item.Files.FirstOrDefault();

                if (file is null)
                    throw new BusinessException(404, "File tidak ditemukan.");

                if (item.Inspection is null)
                    throw new BusinessException(404, "Inspection tidak ditemukan.");

                if (item.Inspection.OrderItem is null)
                    throw new BusinessException(404, "Data order tidak ditemukan.");

                if (item.Inspection.StatusId != InspectionStatus.UNDER_SCORING)
                    throw new BusinessException(409, "Inspection sudah tidak bisa di edit.");

                var upload = request.File;

                if (upload is null || upload.Length <= 0)
                    throw new BusinessException(400, "File tidak boleh kosong.");

                if (upload.Length > 3 * 1024 * 1024)
                    throw new BusinessException(400, "Ukuran file maksimal 3 MB.");

                var allowedTypes = new Dictionary<string, string[]>
                {
                    [".jpg"] = ["image/jpeg"],
                    [".jpeg"] = ["image/jpeg"],
                    [".png"] = ["image/png"],
                    [".webp"] = ["image/webp"]
                };

                var extension = Path.GetExtension(upload.FileName).ToLowerInvariant();

                if (!allowedTypes.TryGetValue(extension, out var mimeTypes))
                    throw new BusinessException(
                        400,
                        "Format file harus JPG, JPEG, PNG, atau WebP.");

                if (!mimeTypes.Contains(
                        upload.ContentType,
                        StringComparer.OrdinalIgnoreCase))
                {
                    throw new BusinessException(400, "Tipe file tidak valid.");
                }

                if (string.IsNullOrWhiteSpace(file.ObjectKey))
                    throw new BusinessException(400, "Object key file tidak valid.");

                var submissionFile = await inspectionRepo.GetSubmissinFile(
                    item.InspectionId,
                    file.ObjectKey,
                    ct);

                if (submissionFile is null)
                    throw new BusinessException(400, "Submission file tidak ditemukan.");

                var now = DateTime.UtcNow;
                var note = request.Note?.Trim();
                var oldFileName = file.FileName;

                // Prepare image stream
                await using var sourceStream = upload.OpenReadStream();

                await using var webpStream =
                    await ImageWebpConverter.ConvertForStorageAsync(
                        sourceStream,
                        maxDimension: 1200,
                        quality: 75,
                        ct: ct);

                var newFileName = $"{Path.GetFileNameWithoutExtension(upload.FileName)}.webp";

                var fileSize = webpStream.Length;
                webpStream.Position = 0;

                // Replace existing S3 object using the same ObjectKey
                await objectStorageService.UploadAsync(
                    webpStream,
                    file.ObjectKey,
                    FileContentTypes.Webp,
                    ct);

                // Update inspection file metadata
                file.FileName = newFileName;
                file.FileSize = fileSize;
                file.ContentType = FileContentTypes.Webp;
                file.UpdatedAt = now;
                file.UpdatedBy = username;
                file.UpdatedNote = note;

                // Update submission file metadata
                submissionFile.FileName = newFileName;
                submissionFile.FileSize = fileSize;
                submissionFile.ContentType = FileContentTypes.Webp;

                // Update inspection result
                item.UpdatedAt = now;
                item.UpdatedNote = note;
                item.UpdatedBy = username;
                item.Note = note;

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = item.Inspection.OrderItem.OrderId,
                    OrderItemId = item.Inspection.OrderItem.Id,
                    EntityId = item.InspectionId,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_ITEM_UPDATE,
                    Description = "Item photo updated",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = JsonSerializer.Serialize(new
                    {
                        ResultId = itemId,
                        OldFileName = oldFileName,
                        NewFileName = newFileName
                    })
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        public async Task<FileDownloadDto?> GetItemPhoto(long id, long itemId, CancellationToken ct)
        {
            var photo = await inspectionRepo.GetInspItemPhoto(itemId, ct);

            if (photo is null) return null;

            if (string.IsNullOrWhiteSpace(photo.ObjectKey))
                throw new BusinessException(400, "Object key error.");

            if (string.IsNullOrWhiteSpace(photo.ContentType))
                throw new BusinessException(400, "Content type file tidak valid.");

            var stream = await objectStorageService.DownloadStreamAsync(photo.ObjectKey, ct);

            return new FileDownloadDto
            {
                Stream = stream,
                FileName = photo.FileName,
                ContentType = photo.ContentType!
            };
        }

        public async Task DamageAdd(long id,string username,DamageAddRequest request,CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            await uow.BeginTransactionAsync(ct);

            string? uploadedObjectKey = null;

            try
            {
                var insp = await inspectionRepo.GetInspForUpdate(id, ct);

                if (insp is null)
                    throw new BusinessException(404, "Inspection tidak ditemukan.");

                if (insp.OrderItem is null)
                    throw new BusinessException(404, "Data order item insp tidak ditemukan.");

                if (insp.StatusId != InspectionStatus.UNDER_SCORING)
                    throw new BusinessException(409, "Inspection sudah tidak bisa di edit.");

                if (!await masterParamRepo.ExistsAsync(
                        request.DamageAreaId,
                        MasterParameterTypes.DAMAGE_AREA,
                        ct))
                    throw new BusinessException(400, "Area tidak valid.");

                if (!await inspectionRepo.ExistsDamageItem(
                        insp.Id,
                        insp.OrderItem.InspectionFormId,
                        request.DamageAreaId,
                        request.FormItemId,
                        ct))
                    throw new BusinessException(400, "Item tidak valid.");

                if (!await inspectionRepo.ExistsDamageNote(request.DamageNoteId, ct))
                    throw new BusinessException(400, "Damage note tidak valid.");

                var upload = request.File;

                if (upload is null || upload.Length <= 0)
                    throw new BusinessException(400, "File tidak boleh kosong.");

                if (upload.Length > 3 * 1024 * 1024)
                    throw new BusinessException(400, "Ukuran file maksimal 3 MB.");

                var allowedTypes = new Dictionary<string, string[]>
                {
                    [".jpg"] = ["image/jpeg"],
                    [".jpeg"] = ["image/jpeg"],
                    [".png"] = ["image/png"],
                    [".webp"] = ["image/webp"]
                };

                var extension = Path.GetExtension(upload.FileName)
                    .ToLowerInvariant();

                if (!allowedTypes.TryGetValue(extension, out var mimeTypes))
                    throw new BusinessException(
                        400,
                        "Format file harus JPG, JPEG, PNG, atau WebP.");

                if (!mimeTypes.Contains(upload.ContentType,StringComparer.OrdinalIgnoreCase))
                    throw new BusinessException(400, "Tipe file tidak valid.");

                var now = DateTime.UtcNow;
                var note = request.Note?.Trim();

                // Create damage result
                var damage = new InspectionDamageResultEn
                {
                    InspectionId = insp.Id,
                    FormItemId = request.FormItemId,
                    SourceType = DamageSourceType.INSPECTION_ITEM,
                    NoteId = request.DamageNoteId,
                    Note = note,
                    CreatedAt = now,
                    CreatedBy = username
                };

                inspectionRepo.AddDamageResult(damage);

                // Save to get generated damage ID
                await uow.SaveChangesAsync(ct);

                // Convert image to WebP
                await using var sourceStream = upload.OpenReadStream();

                await using var webpStream =
                    await ImageWebpConverter.ConvertForStorageAsync(
                        sourceStream,
                        maxDimension: 1200,
                        quality: 75,
                        ct: ct);

                var newFileName = $"{Path.GetFileNameWithoutExtension(upload.FileName)}.webp";

                var objectKey = $"inspections/{insp.Id}/{now:yyyy/MM}/{Guid.NewGuid():N}.webp";

                var fileSize = webpStream.Length;
                webpStream.Position = 0;

                // Upload to S3
                await objectStorageService.UploadAsync(webpStream,objectKey,FileContentTypes.Webp,ct);

                uploadedObjectKey = objectKey;

                // Save damage file metadata
                var localFileId = Guid.NewGuid();

                inspectionRepo.AddDamageFile(new InspectionDamageResultFileEn
                {
                    ResultId = damage.Id,
                    LocalFileId = localFileId,
                    ObjectKey = objectKey,
                    FileName = newFileName,
                    FileSize = fileSize,
                    ContentType = FileContentTypes.Webp,
                    SortNo = 1,
                    UploadedAt = now,
                    CreatedAt = now,
                    CreatedBy = username
                });

                // Save submission file metadata
                inspectionRepo.AddSubmissionFile(new InspectionSubmissionFileEn
                {
                    InspectionId = insp.Id,
                    LocalFileId = localFileId,
                    FileCategory = InspectionFileCategory.DAMAGE_RESULT,
                    FileName = newFileName,
                    ObjectKey = objectKey,
                    ContentType = FileContentTypes.Webp,
                    FileSize = fileSize,
                    UploadStatus = "UPLOADED",
                    UploadedAt = now,
                    CreatedAt = now,
                    CreatedBy = username
                });

                // Update inspection result
                insp.UpdatedAt = now;
                insp.UpdatedNote = note;
                insp.UpdatedBy = username;

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = insp.OrderItem.OrderId,
                    OrderItemId = insp.OrderItem.Id,
                    EntityId = insp.Id,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_DAMAGE_ADD,
                    Description = "Add damage",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = null
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);

                // Cleanup uploaded object if DB transaction fails
                if (!string.IsNullOrWhiteSpace(uploadedObjectKey))
                {
                    try
                    {
                        await objectStorageService.DeleteAsync(
                            uploadedObjectKey,
                            CancellationToken.None);
                    }
                    catch
                    {
                        // Preserve the original exception.
                        // Log cleanup failure if logging is available.
                    }
                }

                throw;
            }
        }

        public async Task DamageUpdate(long id, long damageId, string username, DamageUpdateRequest request, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            await uow.BeginTransactionAsync(ct);

            try
            {
                var damage = await inspectionRepo.GetDamageForUpdate(id, damageId, ct);

                if (damage is null)
                    throw new BusinessException(404, "Damage tidak ditemukan.");

                var inspection = damage.Inspection;

                if (inspection is null)
                    throw new BusinessException(404, "Inspection tidak ditemukan.");


                if (inspection.OrderItem is null)
                    throw new BusinessException(404, "Data order tidak ditemukan.");

                if (inspection.StatusId != InspectionStatus.UNDER_SCORING)
                    throw new BusinessException(400, "Inspection tidak dalam status scoring.");

                var now = DateTime.UtcNow;

                string? oldFileName = null;
                string? newFileName = null;

                // Update form item
                if (request.FormItemId.HasValue)
                {
                    // Validasi FormItemId jika diperlukan.
                    damage.FormItemId = request.FormItemId.Value;
                }

                // Update damage note
                if (request.DamageNoteId.HasValue)
                {
                    // Validasi DamageNoteId jika diperlukan.
                    damage.NoteId = request.DamageNoteId.Value;
                }

                // Update description
                if (request.Note is not null)
                {
                    damage.Note = request.Note.Trim();
                }

                if (request.isActive.HasValue)
                {
                    damage.IsActive = request.isActive.Value;
                }

                // Update photo jika ada file baru
                if (request.File is { Length: > 0 } upload)
                {
                    // Validasi file: extension, content type, maksimal 3 MB.

                    var file = damage.Files.FirstOrDefault();

                    if (file is null)
                        throw new BusinessException(404, "Damage photo tidak ditemukan.");

                    if (string.IsNullOrWhiteSpace(file.ObjectKey))
                        throw new BusinessException(400, "Damage photo belum memiliki storage key.");

                    oldFileName = file.FileName;

                    await using var sourceStream = upload.OpenReadStream();

                    await using var webpStream =
                        await ImageWebpConverter.ConvertForStorageAsync(
                            sourceStream,
                            maxDimension: 1200,
                            quality: 75,
                            ct: ct);

                    newFileName =
                        $"{Path.GetFileNameWithoutExtension(upload.FileName)}.webp";

                    var fileSize = webpStream.Length;
                    webpStream.Position = 0;

                    // Replace photo menggunakan ObjectKey yang sama.
                    await objectStorageService.UploadAsync(
                        webpStream,
                        file.ObjectKey,
                        FileContentTypes.Webp,
                        ct);

                    file.FileName = newFileName;
                    file.FileSize = fileSize;
                    file.ContentType = FileContentTypes.Webp;
                    file.UploadedAt = now;

                    // Update submission file metadata jika menggunakan LocalFileId.
                    var submissionFile = await inspectionRepo.GetSubmissinFile(id, file.ObjectKey, ct);

                    if (submissionFile is not null)
                    {
                        submissionFile.FileName = newFileName;
                        submissionFile.FileSize = fileSize;
                        submissionFile.ContentType = FileContentTypes.Webp;
                        submissionFile.UploadedAt = now;
                    }
                }

                // Update damage result
                damage.UpdatedAt = now;
                damage.UpdatedBy = username;

                // Activity log
                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = inspection.OrderItem.OrderId,
                    OrderItemId = inspection.OrderItem.Id,
                    EntityId = damage.InspectionId,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_DAMAGE_UPDATE,
                    Description = "Damage updated",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = JsonSerializer.Serialize(new
                    {
                        DamageId = damageId,
                        OldFileName = oldFileName,
                        NewFileName = newFileName
                    })
                });

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        public async Task<FileDownloadDto?> GetDamagePhoto(long id, long damageId, CancellationToken ct)
        {
            var photo = await inspectionRepo.GetInspDamagePhoto(damageId, ct);

            if (photo is null) return null;

            if (string.IsNullOrWhiteSpace(photo.ObjectKey))
                throw new BusinessException(400, "Object key error.");

            if (string.IsNullOrWhiteSpace(photo.ContentType))
                throw new BusinessException(400, "Content type file tidak valid.");

            var stream = await objectStorageService.DownloadStreamAsync(photo.ObjectKey, ct);

            return new FileDownloadDto
            {
                Stream = stream,
                FileName = photo.FileName,
                ContentType = photo.ContentType!
            };
        }
    }
}
