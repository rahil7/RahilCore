using Microsoft.Extensions.Options;
using RahilCore.Application.Abstractions.Persistence;
using RahilCore.Application.Abstractions.Storage;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Common.Exceptions;
using RahilCore.Application.Common.Helpers;
using RahilCore.Application.Features.Customers;
using RahilCore.Application.Features.Customers.DTOs;
using RahilCore.Application.Features.Emails;
using RahilCore.Application.Features.Emails.DTOs;
using RahilCore.Application.Features.Emails.Request;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Inspections.Queries;
using RahilCore.Application.Features.Inspections.Request;
using RahilCore.Application.Features.MasterParameters;
using RahilCore.Application.Features.Orders;
using RahilCore.Application.Features.Users;
using RahilCore.Application.Features.Vehicles;
using RahilCore.Application.Options;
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
            IActivityRepository activityRepo,
            IEmailTemplateService emailTemplateService,
            IEmailService emailService,
            IOptions<AppOptions> appOptions
        ) : IInspectionService
    {
        private readonly AppOptions _appOptions = appOptions.Value;

        // options
        public async Task<InspectionFilterOptions?> GetFilterOptions(CancellationToken ct = default)
        {
            var customerTypes = await masterParamRepo
                .GetFilterOptions(MasterParameterTypes.CUST_TYPE, ct);

            var inspectionStatus = await masterParamRepo
                .GetFilterOptions(MasterParameterTypes.INSPECTION_STATUS, ct);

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
                .GetFilterOptions(MasterParameterTypes.VELG_TYPE, ct);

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
                .GetFilterOptions(MasterParameterTypes.DAMAGE_AREA, ct);

            var DamageNotes = await inspectionRepo.GetDamageNotes(ct);

            return new DamageOptions
            {
                DamageAreas = DamageAreas,
                DamageNotes = DamageNotes
            };
        }

        public async Task<IReadOnlyList<FilterOptionDto>> GetDamageAreaItems(long id, long areaId, CancellationToken ct = default)
        {
            return await inspectionRepo.GetDamageAreaItems(id, areaId, ct);
        }

        public async Task<InspectionVehicleOptions?> GetVehicleOptions(CancellationToken ct = default)
        {
            var colors = await vehicleRepo.GetColorLookup(ct);
            var brands = await vehicleRepo.GetBrandLookup(ct);
            var vehicleParams = await masterParamRepo.GetByParamGroups(MasterParameterGroups.VEHICLE, ct);

            return new InspectionVehicleOptions
            {
                Colors = colors,
                Brands = brands,

                BodyTypes = vehicleParams
                    .Where(x => x.ParamType == MasterParameterTypes.CAR_BODY_TYPE)
                    .Select(x => new FilterOptionDto
                    {
                        Id = x.Id,
                        Name = x.ParamName ?? string.Empty
                    })
                    .ToList(),

                Materials = vehicleParams
                    .Where(x => x.ParamType == MasterParameterTypes.INTERIOR_MATERIAL)
                    .Select(x => new FilterOptionDto
                    {
                        Id = x.Id,
                        Name = x.ParamName ?? string.Empty
                    })
                    .ToList(),

                FuelTypes = vehicleParams
                    .Where(x => x.ParamType == MasterParameterTypes.FUEL_TYPE)
                    .Select(x => new FilterOptionDto
                    {
                        Id = x.Id,
                        Name = x.ParamName ?? string.Empty
                    })
                    .ToList(),

                Transmissions = vehicleParams
                    .Where(x => x.ParamType == MasterParameterTypes.TRANSMISSION_TYPE)
                    .Select(x => new FilterOptionDto
                    {
                        Id = x.Id,
                        Name = x.ParamName ?? string.Empty
                    })
                    .ToList(),

                OwnershipTypes = vehicleParams
                    .Where(x => x.ParamType == MasterParameterTypes.OWNERSHIP_TYPE)
                    .Select(x => new FilterOptionDto
                    {
                        Id = x.Id,
                        Name = x.ParamName ?? string.Empty
                    })
                    .ToList()
            };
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

            var insp = await inspectionRepo.GetDetail(id, ct);

            if (
                    insp is null ||
                    insp.OrderItem is null ||
                    insp.OrderItem.Order is null ||
                    insp.OrderItem.Vehicle is null ||
                    insp.OrderItem.InspectionForm is null ||
                    insp.OrderItem.Order.Customer is null
                )
            {
                return null;
            }

            var assignment = await orderRepo.GetOrderAssignment(insp.OrderItem.OrderId, ct);

            var histories = await inspectionRepo.GetHistories(insp.Id, ct);

            var customer = insp.OrderItem.Order.Customer;
            var inspCustomer = new BaseCustomerDto
            {
                CustomerCode = customer.CustCode,
                CustomerName = customer.CustName,
                CustomerTypeId = customer.CustTypeId,
                CustomerType = customer.CustType!.ParamName!,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
            };

            var vehicle = insp.OrderItem.Vehicle;

            var inspVehicle = new InspectionVehicleDto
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

            var report = insp.RptStorageKeyPub == null
                    ? null
                    : new FileAccessDto(
                            Url: "",
                            FileName: insp.RptFileName!,
                            FileType: FileContentTypes.Pdf,
                            FileSize: insp.RptFileSize ?? 0
                        );

            var certificate = insp.CrtStorageKeyPub == null
                    ? null
                    : new FileAccessDto(
                            Url: "",
                            FileName: insp.CrtFileName!,
                            FileType: FileContentTypes.Pdf,
                            FileSize: insp.RptFileSize ?? 0
                        );

            var emailLog = await inspectionRepo.GetSendReport(insp.Id, ct);
            var sendReport = emailLog == null ? null : new InspectionSendReport
            {
                IsSent = emailLog.Status == EmailStatus.SENT,
                RecipientEmail = emailLog.Status == EmailStatus.SENT 
                    ? emailLog.RecipientEmail 
                    : inspCustomer.Email,
                ResendRecipientEmail = inspCustomer.Email,
                SentAt = emailLog.SentAt,
                SentBy = emailLog.SentBy
            };

            return new InspectionDetailDto
            {
                InspectionId = insp.Id,
                InspectionNo = insp.InspectionNo,
                OrderId = insp.OrderItem.OrderId,
                OrderNo = insp.OrderItem.Order.OrderNo,
                StatusId = insp.StatusId,
                StatusName = insp.Status!.ParamName!,
                PicName = insp.OrderItem.Order.PicName,
                PicPhone = insp.OrderItem.Order.PicPhone,
                InspectionFormId = insp.OrderItem.InspectionFormId,
                InspectionFormName = insp.OrderItem.InspectionForm.Name,
                ScheduleAt = insp.OrderItem.Order.ScheduleAt,
                SubmittedAt = insp.SubmittedAt,
                CreatedAt = insp.CreatedAt,
                CreatedBy = insp.CreatedBy,
                CreatedNote = insp.CreatedNote,
                LastActivityAt = insp.UpdatedAt ?? insp.CreatedAt,
                LastActivityBy = insp.UpdatedBy ?? insp.CreatedBy ?? string.Empty,
                LastActivityNote = insp.UpdatedNote ?? insp.CreatedNote,
                Assignment = assignment,
                Histories = histories,
                Customer = inspCustomer,
                Vehicle = inspVehicle,
                Score = new InspectionScoreDto
                {
                    CurrentGrade = insp.CurrentGrade,
                    ScoredAt = insp.ScoredAt,
                    ScoredBy = insp.ScoredBy,
                    ScoredNote = insp.ScoredNote,
                    ApprovedBy = insp.ApprovedBy,
                    ApprovedAt = insp.ApprovedAt,
                    ApprovalNote = insp.ApprovalNote
                },
                Report = report,
                Certificate = certificate,
                SendReport = sendReport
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
                CanRevision = inspection.CanRevision ?? false,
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
                var insp = await inspectionRepo.GetInspForApproval(id, ct);

                if (insp is null)
                    throw new BusinessException(404, "Inspection tidak ditemukan.");

                if (insp.OrderItem is null)
                    throw new BusinessException(404, "Data order item tidak ditemukan.");

                if (insp.OrderItem.Order is null)
                    throw new BusinessException(404, "Data order tidak ditemukan.");

                if (insp.OrderItem.Order.Customer is null)
                    throw new BusinessException(404, "Data customer tidak ditemukan.");

                if (string.IsNullOrWhiteSpace(insp.OrderItem.Order.Customer.Email))
                    throw new BusinessException(409, "Email customer tidak ditemukan.");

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

                var revisionNo = await inspectionRepo.CountRevisionsAsync(insp.Id, ct);
                var now = DateTime.UtcNow;
                var note = request.Note.Trim();

                // 1. Copy Inspection Report: internal -> publish
                var reportPublishKey = insp.RptStorageKeyInt.Replace("/internal/", "/publish/", StringComparison.Ordinal);

                await objectStorageService.CopyAsync(insp.RptStorageKeyInt, reportPublishKey, ct);

                insp.RptStorageKeyPub = reportPublishKey;

                publishedKeys.Add(reportPublishKey);

                // 2. Copy Certificate if available
                if (!string.IsNullOrWhiteSpace(insp.CrtStorageKeyInt))
                {
                    var certificatePublishKey = insp.CrtStorageKeyInt.Replace("/internal/", "/publish/", StringComparison.Ordinal);

                    await objectStorageService.CopyAsync(insp.CrtStorageKeyInt, certificatePublishKey, ct);

                    insp.CrtStorageKeyPub = certificatePublishKey;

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
                insp.CanRevision = revisionNo > 2;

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

                await inspectionRepo.ResetEmailLog(insp.Id, username, insp.OrderItem.Order.Customer.Email, ct);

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

        public async Task RevisionScoring(long id, InspectionApprovalScoringRequest request, string username, CancellationToken ct = default)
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

                var revisionNo = await inspectionRepo.CountRevisionsAsync(insp.Id, ct) + 1;

                // Validate insp status
                if (insp.StatusId != InspectionStatus.APPROVED 
                    || insp.CanRevision != true
                    || revisionNo > 2)
                {
                    throw new BusinessException(409, "Inspection status sudah tidak bisa di revisi.");
                }

                // Get scoring waiting for approval
                var scoring = await inspectionRepo.GetApproveScoring(insp.Id, ct);

                if (scoring is null)
                {
                    throw new BusinessException(404, "Scoring tidak ditemukan.");
                }

                var fromStatusId = insp.StatusId;
                var now = DateTime.UtcNow;
                var note = request.Note.Trim();
                var previousInspectionNo = insp.InspectionNo;

                var newInspectionNo = revisionNo == 1
                    ? $"{previousInspectionNo}-REV"
                    : $"{previousInspectionNo}-REV2";

                // Capture snapshot BEFORE updating data
                var snapshot = JsonSerializer.Serialize(new
                {
                    InspectionNo = previousInspectionNo,
                    InteriorGrade = insp.InteriorGrade,
                    ExteriorGrade = insp.ExteriorGrade,
                    EngineGrade = insp.EngineGrade,
                    CurrentScore = insp.CurrentScore,
                    ScoredAt = insp.ScoredAt,
                    ScoredBy = insp.ScoredBy,
                    ScoredNote = insp.ScoredNote,
                    ApprovedAt = insp.ApprovedAt,
                    ApprovedBy = insp.ApprovedBy,
                    ApprovalNote = insp.ApprovalNote
                });

                // Update scoring round
                scoring.StatusId = InspectionStatus.REVISION;
                scoring.ApprovedBy = username;
                scoring.ApprovedAt = now;
                scoring.ApprovalNote = note;

                // Update snapshot
                insp.InspectionNo = newInspectionNo;
                insp.CanRevision = false;
                insp.StatusId = InspectionStatus.REVISION;
                insp.ApprovedBy = username;
                insp.ApprovedAt = now;
                insp.ApprovalNote = note;
                insp.UpdatedAt = now;
                insp.UpdatedBy = username;
                insp.UpdatedNote = note;

                inspectionRepo.AddRevisionHistory(new InspectionRevisionHistoryEn
                {
                    InspectionId = insp.Id,
                    RevNo = revisionNo,
                    PrevInspNo = previousInspectionNo,
                    NewInspNo = newInspectionNo,
                    Note = note,
                    Snapshot = snapshot,
                    CreatedAt = now,
                    CreatedBy = username
                });

                // Insert status history
                inspectionRepo.AddHistory(new InspectionStatusHistoryEn
                {
                    InspectionId = insp.Id,
                    FromStatusId = fromStatusId,
                    ToStatusId = InspectionStatus.REVISION,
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
                    ActionCodeId = ActivityActionCode.INSP_REVISION_SCORING,
                    Description = "Revision Score",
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

                // Update insp once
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
                var item = await inspectionRepo.GetInspItemPhotoForUpdate(id, itemId, ct);

                if (item is null)
                    throw new BusinessException(404, "Item tidak ditemukan.");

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
                    throw new BusinessException(400,"Format file harus JPG, JPEG, PNG, atau WebP.");

                if (!mimeTypes.Contains(
                        upload.ContentType,
                        StringComparer.OrdinalIgnoreCase))
                {
                    throw new BusinessException(400, "Tipe file tidak valid.");
                }

                var file = item.Files.FirstOrDefault();

                InspectionSubmissionFileEn? submissionFile = null;

                if (file is not null)
                {
                    if (string.IsNullOrWhiteSpace(file.ObjectKey))
                        throw new BusinessException(400, "Object key file tidak valid.");

                    submissionFile = await inspectionRepo.GetSubmissinFile(
                        item.InspectionId,
                        file.ObjectKey,
                        ct);

                    if (submissionFile is null)
                        throw new BusinessException(400, "Submission file tidak ditemukan.");
                }

                var now = DateTime.UtcNow;
                var note = request.Note?.Trim();
                var oldFileName = file?.FileName;

                // Prepare image stream
                await using var sourceStream = upload.OpenReadStream();

                await using var webpStream =
                    await ImageWebpConverter.ConvertForStorageAsync(
                        sourceStream,
                        maxDimension: 1200,
                        quality: 75,
                        ct: ct);

                var newFileName =
                    $"{Path.GetFileNameWithoutExtension(upload.FileName)}.webp";

                var fileSize = webpStream.Length;

                string objectKey;

                if (file is not null && !string.IsNullOrWhiteSpace(file.ObjectKey))
                {
                    // Existing file: replace object using the same ObjectKey
                    objectKey = file.ObjectKey;

                    webpStream.Position = 0;

                    await objectStorageService.UploadAsync(
                        webpStream,
                        objectKey,
                        FileContentTypes.Webp,
                        ct);

                    // Update inspection result file
                    file.FileName = newFileName;
                    file.FileSize = fileSize;
                    file.ContentType = FileContentTypes.Webp;
                    file.UpdatedAt = now;
                    file.UpdatedBy = username;
                    file.UpdatedNote = note;

                    // Update submission file
                    submissionFile!.FileName = newFileName;
                    submissionFile.FileSize = fileSize;
                    submissionFile.ContentType = FileContentTypes.Webp;
                    submissionFile.UploadStatus = "UPLOADED";
                    submissionFile.UploadedAt = now;
                }
                else
                {
                    // New file
                    var localFileId = Guid.NewGuid();
                    var inspCreatedAt = item.Inspection.CreatedAt;

                    objectKey =
                        $"inspections/{item.InspectionId}/{inspCreatedAt:yyyy/MM}/{Guid.NewGuid():N}.webp";

                    webpStream.Position = 0;

                    await objectStorageService.UploadAsync(
                        webpStream,
                        objectKey,
                        FileContentTypes.Webp,
                        ct);

                    // Insert inspection result file
                    inspectionRepo.AddResultFile(new InspectionResultFileEn
                    {
                        ResultId = itemId,
                        LocalFileId = localFileId,
                        FileName = newFileName,
                        ObjectKey = objectKey,
                        ContentType = FileContentTypes.Webp,
                        FileSize = fileSize,
                        SortNo = 1,
                        CreatedAt = now,
                        CreatedBy = username,
                    });

                    // Insert submission file
                    inspectionRepo.AddSubmissionFile(new InspectionSubmissionFileEn
                    {
                        InspectionId = item.InspectionId,
                        LocalFileId = localFileId,
                        FileCategory = InspectionFileCategory.INSPECTION_RESULT,
                        FileName = newFileName,
                        ObjectKey = objectKey,
                        ContentType = FileContentTypes.Webp,
                        FileSize = fileSize,
                        UploadStatus = "UPLOADED",
                        UploadedAt = now,
                        CreatedAt = now,
                        CreatedBy = username
                    });
                }

                // Update inspection result
                item.UpdatedAt = now;
                item.UpdatedNote = note;
                item.UpdatedBy = username;
                item.Note = note;

                // Activity log
                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = item.Inspection.OrderItem.OrderId,
                    OrderItemId = item.Inspection.OrderItem.Id,
                    EntityId = item.InspectionId,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_ITEM_UPDATE,
                    Description = file is null
                        ? "Item photo added"
                        : "Item photo updated",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = JsonSerializer.Serialize(new
                    {
                        ResultId = itemId,
                        OldFileName = oldFileName,
                        NewFileName = newFileName,
                        ObjectKey = objectKey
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

            if (string.IsNullOrWhiteSpace(photo.FileName))
                throw new BusinessException(400, "Filename error.");

            if (string.IsNullOrWhiteSpace(photo.ContentType))
                throw new BusinessException(400, "Content type file tidak valid.");

            var stream = await objectStorageService.DownloadStreamAsync(photo.ObjectKey, ct);

            return new FileDownloadDto
            {
                Stream = stream,
                FileName = photo.FileName,
                ContentType = photo.ContentType ?? FileContentTypes.Webp
            };
        }

        public async Task DamageAdd(long id, string username, DamageAddRequest request, CancellationToken ct = default)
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

                if (!mimeTypes.Contains(upload.ContentType, StringComparer.OrdinalIgnoreCase))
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
                await objectStorageService.UploadAsync(webpStream, objectKey, FileContentTypes.Webp, ct);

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

                // Update insp result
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

            if (string.IsNullOrWhiteSpace(photo.FileName))
                throw new BusinessException(400, "Filename error.");

            if (string.IsNullOrWhiteSpace(photo.ContentType))
                throw new BusinessException(400, "Content type file tidak valid.");

            var stream = await objectStorageService.DownloadStreamAsync(photo.ObjectKey, ct);

            return new FileDownloadDto
            {
                Stream = stream,
                FileName = photo.FileName,
                ContentType = photo.ContentType ?? FileContentTypes.Webp
            };
        }

        public async Task VehicleUpdate(long id, long vehicleId, string username, VehicleUpdateRequest request, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            await uow.BeginTransactionAsync(ct);

            try
            {
                var inspection = await inspectionRepo.GetInspVehicleForUpdate(id, vehicleId, ct);

                if (inspection is null)
                    throw new BusinessException(404, "Inspection tidak ditemukan.");

                if (inspection.OrderItem is null)
                    throw new BusinessException(404, "Data order tidak ditemukan.");

                var vehicle = inspection.OrderItem.Vehicle;

                if (vehicle is null)
                    throw new BusinessException(404, "Data kendaraan tidak ditemukan.");

                if (inspection.StatusId != InspectionStatus.UNDER_SCORING)
                    throw new BusinessException(400, "Inspection tidak dalam status scoring.");

                var now = DateTime.UtcNow;
                var note = request.Note?.Trim();

                // Basic information
                if (request.PlateNo is not null)
                    vehicle.PlateNo = request.PlateNo.Trim();

                if (request.YearOfManufacture.HasValue)
                    vehicle.YearOfManufacture = request.YearOfManufacture.Value;

                if (request.Vin is not null)
                    vehicle.Vin = request.Vin.Trim();

                if (request.EngineNo is not null)
                    vehicle.EngineNo = request.EngineNo.Trim();

                if (request.TaxExpiryDate.HasValue)
                    vehicle.TaxExpiryDate = request.TaxExpiryDate.Value;

                if (request.Odometer.HasValue)
                    vehicle.Odometer = request.Odometer.Value;

                if (request.EngineCapacity.HasValue)
                    vehicle.EngineCapacity = request.EngineCapacity.Value;

                if (request.FirstOwnership.HasValue)
                    vehicle.FirstOwnership = request.FirstOwnership.Value;

                // Brand, model and variant
                if (request.BrandId.HasValue ||
                    request.ModelId.HasValue ||
                    request.VariantId.HasValue)
                {
                    var brandId = request.BrandId ?? vehicle.BrandId;
                    var modelId = request.ModelId ?? vehicle.ModelId;
                    var variantId = request.VariantId ?? vehicle.VariantId;

                    if (brandId.HasValue && modelId.HasValue && variantId.HasValue)
                    {
                        if (!await vehicleRepo.IsValidBrandModelVariantAsync(
                                brandId.Value,
                                modelId.Value,
                                variantId.Value,
                                ct))
                            throw new BusinessException(400, "Brand, model, atau variant tidak valid.");
                    }

                    vehicle.BrandId = brandId;
                    vehicle.ModelId = modelId;
                    vehicle.VariantId = variantId;
                }

                // Exterior color
                if (request.ExteriorColorId.HasValue)
                {
                    if (!await vehicleRepo.ExistsColorAsync(request.ExteriorColorId.Value, ct))
                        throw new BusinessException(400, "Warna eksterior tidak valid.");

                    vehicle.ExteriorColorId = request.ExteriorColorId.Value;
                }

                // Other vehicle parameters
                if (request.BodyTypeId.HasValue)
                    vehicle.BodyTypeId = request.BodyTypeId.Value;

                if (request.InteriorColorId.HasValue)
                {
                    if (!await vehicleRepo.ExistsColorAsync(
                            request.InteriorColorId.Value, ct))
                        throw new BusinessException(400, "Warna interior tidak valid.");

                    vehicle.InteriorColorId = request.InteriorColorId.Value;
                }

                if (request.InteriorMaterialId.HasValue)
                    vehicle.InteriorMaterialId = request.InteriorMaterialId.Value;

                if (request.FuelTypeId.HasValue)
                    vehicle.FuelTypeId = request.FuelTypeId.Value;

                if (request.TransmissionId.HasValue)
                    vehicle.TransmissionId = request.TransmissionId.Value;

                if (request.OwnershipTypeId.HasValue)
                    vehicle.OwnershipTypeId = request.OwnershipTypeId.Value;

                // Update vehicle photo
                if (request.Photo is { Length: > 0 } upload)
                {
                    // Validasi extension, content type, dan maksimal 3 MB.

                    await using var sourceStream = upload.OpenReadStream();

                    await using var webpStream =
                        await ImageWebpConverter.ConvertForStorageAsync(
                            sourceStream,
                            maxDimension: 1200,
                            quality: 75,
                            ct: ct);

                    var fileName = $"{Path.GetFileNameWithoutExtension(upload.FileName)}.webp";

                    var fileSize = webpStream.Length;

                    // Gunakan key lama jika tersedia.
                    var objectKey = vehicle.StorageKey;

                    // Jika belum memiliki foto, buat object key baru.
                    if (string.IsNullOrWhiteSpace(objectKey))
                    {
                        objectKey = $"inspections/{id}/{now:yyyy/MM}/vehicles/{Guid.NewGuid():N}.webp";
                    }

                    var submissionFile = await inspectionRepo.GetSubmissinFile(inspection.Id, objectKey, ct);

                    webpStream.Position = 0;

                    await objectStorageService.UploadAsync(webpStream, objectKey, FileContentTypes.Webp, ct);

                    vehicle.FileName = fileName;
                    vehicle.StorageKey = objectKey;
                    vehicle.FileType = FileContentTypes.Webp;
                    vehicle.FileSize = fileSize;

                    if (submissionFile != null)
                    {
                        submissionFile.FileName = fileName;
                        submissionFile.FileSize = fileSize;
                        submissionFile.ContentType = FileContentTypes.Webp;
                    }
                }

                vehicle.UpdatedAt = now;
                vehicle.UpdatedBy = username;
                vehicle.UpdatedNote = note;

                // Update insp result
                inspection.UpdatedAt = now;
                inspection.UpdatedNote = note;
                inspection.UpdatedBy = username;

                activityRepo.Add(new ActivityLogEn
                {
                    OrderId = inspection.OrderItem.OrderId,
                    OrderItemId = inspection.OrderItem.Id,
                    EntityId = inspection.Id,
                    EntityTypeId = ActivityEntityType.INSPECTION,
                    ActionCodeId = ActivityActionCode.INSP_ITEM_UPDATE,
                    Description = "Inspetion vehicle updated",
                    ActorUsername = username,
                    CreatedAt = now,
                    Metadata = JsonSerializer.Serialize(new
                    {
                        VehicleId = vehicle.Id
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

        public async Task<FileDownloadDto?> DownloadVehiclePhoto(long id, long vehicleId, CancellationToken ct = default)
        {
            var photo = await inspectionRepo.GetInspVehiclePhoto(id, vehicleId, ct);

            if (photo is null) return null;

            if (string.IsNullOrWhiteSpace(photo.StorageKey))
                throw new BusinessException(400, "Object key error.");

            if (string.IsNullOrWhiteSpace(photo.FileName))
                throw new BusinessException(400, "Filename error.");

            if (string.IsNullOrWhiteSpace(photo.FileType))
                throw new BusinessException(400, "Content type file tidak valid.");

            var stream = await objectStorageService.DownloadStreamAsync(photo.StorageKey, ct);

            return new FileDownloadDto
            {
                Stream = stream,
                FileName = photo.FileName,
                ContentType = photo.FileType ?? FileContentTypes.Webp
            };
        }

        public async Task SendReport(long id, string username, CancellationToken ct = default)
        {
            // 1. Get insp data
            var inspection = await inspectionRepo.GetInspectionForSendReport(id, ct);

            if (inspection is null)
                throw new BusinessException(404, "Inspection tidak ditemukan.");

            if (inspection.StatusId != InspectionStatus.APPROVED)
                throw new BusinessException(400, "Inspection belum berstatus approved.");

            var orderItem = inspection.OrderItem
                ?? throw new BusinessException(400, "Data order tidak ditemukan.");

            var vehicle = orderItem.Vehicle
                ?? throw new BusinessException(400, "Data kendaraan tidak ditemukan.");

            var customer = orderItem.Order?.Customer
                ?? throw new BusinessException(400, "Data customer tidak ditemukan.");

            var recipientEmail = customer.Email?.Trim();

            if (string.IsNullOrWhiteSpace(recipientEmail))
                throw new BusinessException(400, "Email customer belum tersedia.");

            if (string.IsNullOrWhiteSpace(inspection.RptStorageKeyPub))
                throw new BusinessException(400, "Laporan inspeksi belum tersedia.");

            if (string.IsNullOrWhiteSpace(_appOptions.PublicBaseUrl))
                throw new InvalidOperationException("Public API URL belum dikonfigurasi.");

            // 2. Reserve email attempt
            long attemptId = 0;

            List<string> ccEmails = [];
            List<string> bccEmails = [];

            var maxAttemptsReached = false;

            await uow.BeginTransactionAsync(ct);

            try
            {
                var emailLog = await inspectionRepo.GetEmailLogForUpdate(id, ct);

                if (emailLog is null)
                    throw new BusinessException(
                        400,
                        "Data pengiriman email belum tersedia.");

                if (emailLog.SentCount >= emailLog.MaxAttempts)
                {
                    emailLog.Status = EmailStatus.MAX_ATTEMPTS;
                    emailLog.UpdatedAt = DateTime.UtcNow;

                    maxAttemptsReached = true;
                }
                else if (emailLog.Status == EmailStatus.SENDING)
                {
                    throw new BusinessException(
                        409,
                        "Pengiriman email sedang diproses.");
                }
                else
                {
                    var now = DateTime.UtcNow;
                    var attemptNo = emailLog.AttemptCount + 1;

                    ccEmails = emailLog.CcEmails?.ToList() ?? [];
                    bccEmails = emailLog.BccEmails?.ToList() ?? [];

                    emailLog.RecipientEmail = recipientEmail;
                    emailLog.Status = EmailStatus.SENDING;
                    emailLog.AttemptCount = attemptNo;
                    emailLog.LastAttemptAt = now;
                    emailLog.LastError = null;
                    emailLog.UpdatedAt = now;

                    var attempt = new InspectionEmailAttemptEn
                    {
                        EmailLogId = emailLog.Id,
                        CycleNo = emailLog.CycleNo,
                        AttemptNo = attemptNo,
                        RecipientEmail = recipientEmail,
                        Status = EmailStatus.SENDING,
                        AttemptedAt = now
                    };

                    inspectionRepo.AddEmailAttempt(attempt);

                    activityRepo.Add(new ActivityLogEn
                    {
                        OrderId = orderItem.OrderId,
                        OrderItemId = orderItem.Id,
                        EntityId = inspection.Id,
                        EntityTypeId = ActivityEntityType.INSPECTION,
                        ActionCodeId = ActivityActionCode.INSP_SEND_REPORT,
                        Description = "Send Report",
                        ActorUsername = username,
                        CreatedAt = now,
                        Metadata = null
                    });

                    await uow.SaveChangesAsync(ct);

                    attemptId = attempt.Id;
                }

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }

            if (maxAttemptsReached)
            {
                throw new BusinessException(
                    400,
                    "Batas maksimal pengiriman email sudah tercapai.");
            }

            if (attemptId == 0)
                throw new InvalidOperationException(
                    "Email attempt tidak berhasil dibuat.");

            // 3. Send email
            var emailSent = false;

            try
            {
                // Create pending public access token
                var publicToken = await inspectionRepo.CreatePublicAccessToken(
                    inspection.Id,
                    username,
                    ct);

                var baseUrl = _appOptions.PublicBaseUrl.TrimEnd('/');

                var reportUrl =
                    $"{baseUrl}/api/public/inspections/{publicToken}/report";

                string? certificateUrl = null;

                if (!string.IsNullOrWhiteSpace(inspection.CrtStorageKeyPub))
                {
                    certificateUrl =
                        $"{baseUrl}/api/public/inspections/{publicToken}/certificate";
                }

                var vehicleName = string.Join(
                    " ",
                    new[]
                    {
                vehicle.Brand?.Name,
                vehicle.Model?.Name
                    }.Where(x => !string.IsNullOrWhiteSpace(x)));

                if (string.IsNullOrWhiteSpace(vehicleName))
                    vehicleName = "Kendaraan";

                var emailBody = await emailTemplateService.RenderInspectionReportAsync(
                    new InspectionReportEmailDto
                    {
                        CustomerName = customer.CustName,
                        VehicleName = vehicleName,
                        PlateNo = vehicle.PlateNo ?? "-",
                        ReportUrl = reportUrl,
                        CertificateUrl = certificateUrl
                    },
                    ct);

                var emailResult = await emailService.SendAsync(
                    new EmailSendRequest
                    {
                        To = recipientEmail,
                        Cc = ccEmails,
                        Bcc = bccEmails,
                        Subject = $"Laporan Hasil Inspeksi - {vehicleName} {vehicle.PlateNo}",
                        Body = emailBody
                    },
                    ct);

                // SMTP has accepted the email.
                emailSent = true;

                // 4. Activate token and mark email as SENT
                await uow.BeginTransactionAsync(ct);

                try
                {
                    var emailLog = await inspectionRepo.GetEmailLogForUpdate(id, ct);

                    var attempt = await inspectionRepo.GetEmailAttempt(attemptId, ct);

                    if (emailLog is null || attempt is null)
                        throw new InvalidOperationException(
                            "Email log atau attempt tidak ditemukan.");

                    var now = DateTime.UtcNow;

                    // Activate new token and revoke previous active tokens
                    await inspectionRepo.ActivatePublicAccessToken(
                        inspection.Id,
                        publicToken,
                        username,
                        ct);

                    emailLog.SentCount++;

                    emailLog.Status =
                        emailLog.SentCount >= emailLog.MaxAttempts
                            ? EmailStatus.MAX_ATTEMPTS
                            : EmailStatus.SENT;

                    emailLog.SentAt = now;
                    emailLog.SentBy = username;
                    emailLog.LastError = null;
                    emailLog.UpdatedAt = now;

                    attempt.Status = EmailStatus.SENT;
                    attempt.ProviderMessageId = emailResult.MessageId;
                    attempt.CompletedAt = now;

                    await uow.SaveChangesAsync(ct);
                    await uow.CommitAsync(ct);
                }
                catch
                {
                    await uow.RollbackAsync(CancellationToken.None);
                    throw;
                }
            }
            catch (Exception ex)
            {
                // 5. Mark email as FAILED only if SMTP did not accept it.
                // If SMTP accepted it but database finalization failed,
                // keep the log as SENDING for manual reconciliation.
                if (!emailSent)
                {
                    try
                    {
                        await uow.BeginTransactionAsync(CancellationToken.None);

                        var emailLog = await inspectionRepo.GetEmailLogForUpdate(
                            id,
                            CancellationToken.None);

                        var attempt = await inspectionRepo.GetEmailAttempt(
                            attemptId,
                            CancellationToken.None);

                        if (emailLog is not null && attempt is not null)
                        {
                            var now = DateTime.UtcNow;

                            emailLog.Status =
                                emailLog.SentCount >= emailLog.MaxAttempts
                                    ? EmailStatus.MAX_ATTEMPTS
                                    : EmailStatus.FAILED;

                            emailLog.LastError = ex.Message;
                            emailLog.UpdatedAt = now;

                            attempt.Status = EmailStatus.FAILED;
                            attempt.ErrorMessage = ex.Message;
                            attempt.CompletedAt = now;

                            await uow.SaveChangesAsync(CancellationToken.None);
                        }

                        await uow.CommitAsync(CancellationToken.None);
                    }
                    catch
                    {
                        await uow.RollbackAsync(CancellationToken.None);
                        throw;
                    }
                }

                throw;
            }
        }

        public async Task<FileDownloadDto?> ReportDownload(long id, CancellationToken ct = default)
        {
            var insp = await inspectionRepo.GetInspectionById(id, ct);

            if (insp is null) return null;

            if (string.IsNullOrWhiteSpace(insp.RptStorageKeyPub))
                throw new BusinessException(400, "Report tidak tersedia.");

            if (string.IsNullOrWhiteSpace(insp.RptFileName))
                throw new BusinessException(400, "Filename error.");

            var stream = await objectStorageService.DownloadStreamAsync(insp.RptStorageKeyPub, ct);

            return new FileDownloadDto
            {
                Stream = stream,
                FileName = insp.RptFileName,
                ContentType = FileContentTypes.Pdf
            };
        }

        public async Task<FileDownloadDto?> CertificateDownload(long id, CancellationToken ct = default)
        {
            var insp = await inspectionRepo.GetInspectionById(id, ct);

            if (insp is null) return null;

            if (string.IsNullOrWhiteSpace(insp.CrtStorageKeyPub))
                throw new BusinessException(400, "Sertificate tidak tersedia.");

            if (string.IsNullOrWhiteSpace(insp.CrtFileName))
                throw new BusinessException(400, "Filename error.");

            var stream = await objectStorageService.DownloadStreamAsync(insp.CrtStorageKeyPub, ct);

            return new FileDownloadDto
            {
                Stream = stream,
                FileName = insp.CrtFileName,
                ContentType = FileContentTypes.Pdf
            };
        }
    }
}
