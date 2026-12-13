using RahilCore.Application.Abstractions.Storage;
using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Common.Exceptions;
using RahilCore.Application.Features.Customers;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Inspections.Queries;
using RahilCore.Application.Features.MasterParameters;
using RahilCore.Application.Features.Orders;
using RahilCore.Application.Features.Users;
using RahilCore.Application.Features.Vehicles;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.MasterData;
using System.Text.Json;

namespace RahilCore.Application.Features.Inspections
{
    public class InspectionService(
            IInspectionRepository inspectionRepo,
            IOrderRepository orderRepo,
            IUserRepository userRepo,
            IMasterParameterRepository masterParameterRepo,
            IActivityRepository activityRepo,
            IVehicleRepository vehicleRepo,
            IObjectStorageService objectStorageService
        ) : IInspectionService
    {
        // options
        public async Task<InspectionFilterOptions?> GetFilterOptionsAsync(CancellationToken ct = default)
        {
            var customerTypes = await masterParameterRepo
                .GetFilterOptionsAsync(MasterParameterTypes.CUST_TYPE, ct);

            var inspectionStatus = await masterParameterRepo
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

            BaseAssignmentDto? assignment = await orderRepo.GetOrderAssignment(inspection.OrderItem.OrderId, ct);
            IReadOnlyList<BaseActivityDto> activities = await activityRepo.GetByOrderIdAsync(inspection.OrderItem.OrderId, ct);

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
                CreatedAt = inspection.OrderItem.Order.CreatedAt,
                CreatedBy = inspection.OrderItem.Order.CreatedBy,
                CreatedNote = inspection.OrderItem.Order.CreatedNote,
                LastActivityAt = inspection.OrderItem.Order.UpdatedAt ?? inspection.OrderItem.Order.CreatedAt,
                LastActivityBy = inspection.OrderItem.Order.UpdatedBy ?? inspection.OrderItem.Order.CreatedBy ?? string.Empty,
                LastActivityNote = inspection.OrderItem.Order.UpdatedNote ?? inspection.OrderItem.Order.CreatedNote,
                Assignment = assignment,
                Activities = activities,
                Customer = inspectionCustomer,
                Vehicle = inspectionVehicle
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

                                    Items = subsection
                                        .Select(x => new InspectionItemDto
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
                                        })
                                        .ToList()
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .ToList();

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
                StatusName = inspection.Status?.ParamName?? string.Empty,
                Vehicle = inspectionVehicle,
                InspectionGroup = inspectionGroup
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
    }
}
