using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Common.Exceptions;
using RahilCore.Application.Common.Helpers;
using RahilCore.Application.Features.Customers;
using RahilCore.Application.Features.Inspections;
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
using RahilCore.Infrastructure.Persistence.DbContext;
using System.Security.Cryptography;
using System.Text;

namespace RahilCore.Infrastructure.Persistence.Repositories
{
    public sealed class InspectionRepository(RahilCoreDbContext context) : IInspectionRepository
    {
        public void Add(InspectionEn inspection)
        {
            context.Inspections.Add(inspection);
        }

        public void AddRange(IEnumerable<InspectionEn> inspections)
        {
            context.Inspections.AddRange(inspections);
        }

        public void AddHistoryRange(List<InspectionStatusHistoryEn> inspectionStatusHistories)
        {
            context.InspectionStatusHistories.AddRange(inspectionStatusHistories);
        }

        public void AddHistory(InspectionStatusHistoryEn inspectionStatusHistories)
        {
            context.InspectionStatusHistories.Add(inspectionStatusHistories);
        }

        public void Delete(InspectionEn inspection)
        {
            context.Inspections.Remove(inspection);
        }

        public async Task DeleteByOrderItemId(long orderItemId, CancellationToken ct = default)
        {
            await context.Inspections
                .Where(x => x.OrderItemId == orderItemId)
                .ExecuteDeleteAsync(ct);
        }

        public async Task<InspectionEn?> GetDetail(long id, CancellationToken ct = default)
        {
            return await context.Inspections
                .AsNoTracking()
                .Include(x => x.Status)
                .Include(x => x.OrderItem!).ThenInclude(x => x.InspectionForm)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Order!).ThenInclude(x => x.Customer)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Order!).ThenInclude(x => x.Customer!).ThenInclude(x => x.CustType)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Brand)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Model)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Variant)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.BodyType)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.ExteriorColor)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.InteriorColor)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.InteriorMaterial)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.FuelType)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Transmission)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.OwnershipType)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<InspectionEn?> GetInspectionReport(long inspectionId, CancellationToken ct)
        {
            return await context.Inspections
                .AsNoTracking()
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Brand)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Model)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Variant)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.BodyType)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.ExteriorColor)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.InteriorColor)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.InteriorMaterial)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.FuelType)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Transmission)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.OwnershipType)
                .FirstOrDefaultAsync(x => x.Id == inspectionId, ct);
        }

        public async Task<InspectionEn?> GetByOrderItemId(long orderItemId, CancellationToken ct = default)
        {
            return await context.Inspections.FirstOrDefaultAsync(x => x.OrderItemId == orderItemId, ct);
        }

        public async Task<IReadOnlyList<FilterOptionDto>> GetInspFormsForFilter(CancellationToken ct)
        {
            return await context.MasterInspectionForms
                .AsNoTracking()
                .Select(x => new FilterOptionDto
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync(ct);
        }

        public async Task<(IReadOnlyList<InspectionListDto> items, int totalItems)> GetPagedAsync(InspectionListQuery query, CancellationToken ct = default)
        {
            var inspections = context.Inspections
                .AsNoTracking()
                .AsQueryable();

            // 1. Search: hanya satu field per request.
            if (!string.IsNullOrWhiteSpace(query.SearchBy) && !string.IsNullOrWhiteSpace(query.SearchKey))
            {
                var searchKey = $"%{query.SearchKey.Trim()}%";

                inspections = query.SearchBy.Trim().ToLowerInvariant() switch
                {
                    "orderno" => inspections.Where(x =>
                        EF.Functions.ILike(x.OrderItem!.Order!.OrderNo, searchKey)),

                    "inspectionno" => inspections.Where(x =>
                        EF.Functions.ILike(x.InspectionNo, searchKey)),

                    "plateno" => inspections.Where(x =>
                        x.OrderItem!.Vehicle!.PlateNo != null &&
                        EF.Functions.ILike(x.OrderItem.Vehicle.PlateNo, searchKey)),

                    "brand" => inspections.Where(x =>
                        x.OrderItem!.Vehicle!.Brand != null &&
                        EF.Functions.ILike(x.OrderItem.Vehicle.Brand.Name, searchKey)),

                    "model" => inspections.Where(x =>
                        x.OrderItem!.Vehicle!.Model != null &&
                        EF.Functions.ILike(x.OrderItem.Vehicle.Model.Name, searchKey)),

                    "variant" => inspections.Where(x =>
                        x.OrderItem!.Vehicle!.Variant != null &&
                        EF.Functions.ILike(x.OrderItem.Vehicle.Variant.Name, searchKey)),

                    "custcode" => inspections.Where(x =>
                        EF.Functions.ILike(x.OrderItem!.Order!.Customer!.CustCode, searchKey)),

                    "custname" => inspections.Where(x =>
                        EF.Functions.ILike(x.OrderItem!.Order!.Customer!.CustName, searchKey)),

                    _ => inspections
                };
            }

            // 2. Filtering.
            var scheduleFrom = DateTimeHelper.JakartaToUtc(query.ScheduleFrom!.Value);
            inspections = inspections.Where(x => x.OrderItem!.Order!.ScheduleAt >= scheduleFrom);

            var scheduleTo = DateTimeHelper.JakartaToUtc(query.ScheduleTo!.Value.AddDays(1));
            inspections = inspections.Where(x => x.OrderItem!.Order!.ScheduleAt < scheduleTo);

            if (query.CustTypeIds is { Count: > 0 })
            {
                inspections = inspections.Where(x =>
                    x.OrderItem!.Order!.Customer != null &&
                    x.OrderItem!.Order!.Customer!.CustType != null &&
                    query.CustTypeIds.Contains(x.OrderItem!.Order!.Customer!.CustType.Id));
            }

            if (query.StatusIds is { Count: > 0 })
            {
                inspections = inspections.Where(x => query.StatusIds.Contains(x.StatusId));
            }

            if (query.Inspectors is { Count: > 0 })
            {
                inspections = inspections.Where(x =>
                    context.InspectionOrderAssignments.Any(a =>
                        a.OrderId == x.OrderItem!.OrderId &&
                        a.EndedAt == null &&
                        query.Inspectors.Contains(a.InspectorUsername)
                    )
                );
            }

            // 3. Hitung total data setelah filter, sebelum pagination.
            var totalItems = await inspections.CountAsync(ct);

            // 4. Sorting.
            var sortBy = string.IsNullOrWhiteSpace(query.SortBy)
                ? InspectionQueryMetadata.DefaultSortBy
                : query.SortBy.Trim().ToLowerInvariant();

            var descending = !string.Equals(query.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<InspectionEn> orderedResult = sortBy switch
            {
                "orderno" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Order!.OrderNo)
                    : inspections.OrderBy(x => x.OrderItem!.Order!.OrderNo),

                "inspectionno" => descending
                    ? inspections.OrderByDescending(x => x.InspectionNo)
                    : inspections.OrderBy(x => x.InspectionNo),

                "statusid" => descending
                    ? inspections.OrderByDescending(x => x.Status!.ParamName)
                    : inspections.OrderBy(x => x.Status!.ParamName),

                "scheduleat" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Order!.ScheduleAt)
                    : inspections.OrderBy(x => x.OrderItem!.Order!.ScheduleAt),

                "custcode" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Order!.Customer!.CustCode)
                    : inspections.OrderBy(x => x.OrderItem!.Order!.Customer!.CustCode),

                "custname" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Order!.Customer!.CustName)
                    : inspections.OrderBy(x => x.OrderItem!.Order!.Customer!.CustName),

                "custtypename" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Order!.Customer!.CustType!.ParamName)
                    : inspections.OrderBy(x => x.OrderItem!.Order!.Customer!.CustType!.ParamName),

                "plateno" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Vehicle!.PlateNo)
                    : inspections.OrderBy(x => x.OrderItem!.Vehicle!.PlateNo),

                "brand" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Vehicle!.Brand!.Name)
                    : inspections.OrderBy(x => x.OrderItem!.Vehicle!.Brand!.Name),

                "model" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Vehicle!.Model!.Name)
                    : inspections.OrderBy(x => x.OrderItem!.Vehicle!.Model!.Name),

                "variant" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Vehicle!.Variant!.Name)
                    : inspections.OrderBy(x => x.OrderItem!.Vehicle!.Variant!.Name),

                "inspectorname" => descending
                    ? inspections.OrderByDescending(x => context.InspectionOrderAssignments
                        .Where(a => a.OrderId == x.OrderItem!.OrderId && a.EndedAt == null)
                        .Select(a => a.Inspector!.DisplayName)
                        .FirstOrDefault())
                    : inspections.OrderBy(x => context.InspectionOrderAssignments
                        .Where(a => a.OrderId == x.OrderItem!.OrderId && a.EndedAt == null)
                        .Select(a => a.Inspector!.DisplayName)
                        .FirstOrDefault()),

                "lastactivityat" => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Order!.UpdatedAt ?? x.OrderItem!.Order!.CreatedAt)
                    : inspections.OrderBy(x => x.OrderItem!.Order!.UpdatedAt ?? x.OrderItem!.Order!.CreatedAt),

                _ => descending
                    ? inspections.OrderByDescending(x => x.OrderItem!.Order!.UpdatedAt ?? x.OrderItem!.Order!.CreatedAt)
                    : inspections.OrderBy(x => x.OrderItem!.Order!.UpdatedAt ?? x.OrderItem!.Order!.CreatedAt)
            };

            orderedResult = descending
                ? orderedResult.ThenByDescending(x => x.Id)
                : orderedResult.ThenBy(x => x.Id);

            // 5. Projection ke DTO.
            var page = Math.Max(1, query.Page);
            var pageSize = Math.Clamp(query.PageSize, 1, 100);

            var items = await orderedResult
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new InspectionListDto
                {
                    Id = x.Id,
                    OrderNo = x.OrderItem!.Order!.OrderNo,
                    InspectionNo = x.InspectionNo,
                    StatusId = x.StatusId,
                    StatusName = x.Status!.ParamName,
                    ScheduleAt = x.OrderItem!.Order!.ScheduleAt,
                    CustomerCode = x.OrderItem!.Order!.Customer!.CustCode,
                    CustomerName = x.OrderItem!.Order!.Customer!.CustName,
                    CustomerType = x.OrderItem!.Order!.Customer!.CustType!.ParamCode,
                    PlateNo = x.OrderItem!.Vehicle!.PlateNo,
                    Brand = x.OrderItem!.Vehicle!.Brand!.Name,
                    Model = x.OrderItem!.Vehicle!.Model!.Name,
                    Variant = x.OrderItem!.Vehicle!.Variant!.Name,
                    LastActivityAt = x.OrderItem!.Order!.UpdatedAt ?? x.OrderItem!.Order!.CreatedAt,
                    LastActivityBy = x.OrderItem!.Order!.UpdatedBy ?? x.OrderItem!.Order!.CreatedBy,
                    LastActivityNote = x.OrderItem!.Order!.UpdatedNote ?? x.OrderItem!.Order!.CreatedNote,
                    InspectorName = context.InspectionOrderAssignments
                        .Where(a => a.OrderId == x.OrderItem!.OrderId && a.EndedAt == null)
                        .Select(a => a.Inspector!.DisplayName)
                        .FirstOrDefault() ?? "",

                    InspectorUsername = context.InspectionOrderAssignments
                        .Where(a => a.OrderId == x.OrderItem!.OrderId && a.EndedAt == null)
                        .Select(a => a.InspectorUsername)
                        .FirstOrDefault() ?? "",

                })
                .ToListAsync(ct);

            return (items, totalItems);
        }

        public async Task<InspectionEn?> GetScoring(long id, CancellationToken ct)
        {
            return await context.Inspections
                .AsNoTracking()
                .Include(x => x.Status)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Order!)
                .Include(x => x.OrderItem!).ThenInclude(x => x.InspectionForm)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Brand)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Model)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Variant)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.BodyType)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.ExteriorColor)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.InteriorColor)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.InteriorMaterial)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.FuelType)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.Transmission)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle!).ThenInclude(x => x.OwnershipType)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<IReadOnlyList<MasterInspectionFormItemEn>> GetItemScoring(long id, CancellationToken ct = default)
        {
            var formId = await context.Inspections
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => x.OrderItem!.InspectionFormId)
                .FirstOrDefaultAsync(ct);

            return await context.MasterInspectionFormItems
                .AsNoTracking()
                .AsSplitQuery()
                .Where(x => x.FormId == formId && x.IsActive)
                .Include(x => x.Group)
                .Include(x => x.Section)
                .Include(x => x.Subsection)
                .Include(x => x.Item)
                .Include(x => x.Results.Where(r => r.InspectionId == id))
                    .ThenInclude(r => r.Files.OrderBy(f => f.SortNo))
                .OrderBy(x => x.GroupSortNo)
                .ThenBy(x => x.SectionSortNo)
                .ThenBy(x => x.SubsectionSortNo)
                .ThenBy(x => x.ItemSortNo)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<MasterInspectionFormItemEn>> GetMobileInspectionForm(CancellationToken ct = default)
        {
            return await context.MasterInspectionFormItems
                .AsNoTracking()
                .Where(x => x.IsActive)
                .Include(x => x.Form)
                .Include(x => x.Group)
                .Include(x => x.Section)
                .Include(x => x.Subsection)
                .Include(x => x.Item)
                    .OrderBy(x => x.GroupSortNo)
                    .ThenBy(x => x.SectionSortNo)
                    .ThenBy(x => x.SubsectionSortNo)
                    .ThenBy(x => x.ItemSortNo)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<MobileInspectionListDto>> GetMobileInspections(string username, CancellationToken ct = default)
        {
            var assignedOrders = context.InspectionOrderAssignments
                .AsNoTracking()
                .Where(x =>
                    x.InspectorUsername == username &&
                    x.StatusId == AssignmentStatus.ASSIGNED);

            return await context.Inspections
                .AsNoTracking()
                .Where(i =>
                    i.StatusId == InspectionStatus.PENDING &&
                    assignedOrders.Any(a => a.OrderId == i.OrderItem!.OrderId))
                .Select(i => new MobileInspectionListDto
                {
                    AssignmentId = assignedOrders
                        .Where(a => a.OrderId == i.OrderItem!.OrderId)
                        .Select(a => a.Id)
                        .FirstOrDefault(),

                    // Mapping Inspection
                    InspectionId = i.Id,
                    InspectionNo = i.InspectionNo,
                    StatusId = i.StatusId,
                    StatusName = i.Status!.ParamName!,
                    FormId = i.OrderItem!.InspectionFormId,
                    FormName = i.OrderItem!.InspectionForm!.Name,

                    // Mapping Order
                    OrderNo = i.OrderItem!.Order!.OrderNo,
                    ScheduleAt = i.OrderItem!.Order!.ScheduleAt,

                    // Mapping Customer
                    CustomerCode = i.OrderItem!.Order!.Customer!.CustCode,
                    CustomerName = i.OrderItem!.Order!.Customer!.CustName,
                    CustomerTypeId = i.OrderItem!.Order!.Customer!.CustTypeId,
                    CustomerTypeName = i.OrderItem!.Order!.Customer!.CustType!.ParamName!,
                    CustomerPhone = i.OrderItem!.Order!.Customer!.Phone!,
                    CustomerEmail = i.OrderItem!.Order!.Customer!.Email!,
                    CustomerAddress = i.OrderItem!.Order!.Customer!.Address,
                    CustomerCity = i.OrderItem!.Order!.Customer!.City!.Name,

                    // Mapping Vehicle
                    PlateNo = i.OrderItem!.Vehicle!.PlateNo,
                    YearOfManufacture = i.OrderItem!.Vehicle!.YearOfManufacture,
                    Vin = i.OrderItem!.Vehicle!.Vin,
                    EngineNo = i.OrderItem!.Vehicle!.EngineNo,
                    TaxExpiryDate = i.OrderItem!.Vehicle!.TaxExpiryDate,
                    Odometer = i.OrderItem!.Vehicle!.Odometer,
                    EngineCapacity = i.OrderItem!.Vehicle!.EngineCapacity,
                    FirstOwnership = i.OrderItem!.Vehicle!.FirstOwnership,

                    BrandId = i.OrderItem!.Vehicle!.BrandId,
                    BrandName = i.OrderItem!.Vehicle!.Brand == null ? null
                        : i.OrderItem!.Vehicle!.Brand.Name,

                    ModelId = i.OrderItem!.Vehicle!.ModelId,
                    ModelName = i.OrderItem!.Vehicle!.Model == null ? null
                        : i.OrderItem!.Vehicle!.Model.Name,

                    VariantId = i.OrderItem!.Vehicle!.VariantId,
                    VariantName = i.OrderItem!.Vehicle!.Variant == null ? null
                        : i.OrderItem!.Vehicle!.Variant.Name,

                    ExteriorColorId = i.OrderItem!.Vehicle!.ExteriorColorId,
                    ExteriorColorName = i.OrderItem!.Vehicle!.ExteriorColor == null ? null
                        : i.OrderItem!.Vehicle!.ExteriorColor.Name,

                    BodyTypeId = i.OrderItem!.Vehicle!.BodyTypeId,
                    BodyTypeName = i.OrderItem!.Vehicle!.BodyType == null ? null
                        : i.OrderItem!.Vehicle!.BodyType.ParamName,

                    InteriorColorId = i.OrderItem!.Vehicle!.InteriorColorId,
                    InteriorColorName = i.OrderItem!.Vehicle!.InteriorColor == null ? null
                        : i.OrderItem!.Vehicle!.InteriorColor.Name,

                    FuelTypeId = i.OrderItem!.Vehicle!.FuelTypeId,
                    FuelTypeName = i.OrderItem!.Vehicle!.FuelType == null ? null
                        : i.OrderItem!.Vehicle!.FuelType.ParamName,

                    TransmissionId = i.OrderItem!.Vehicle!.TransmissionId,
                    TransmissionName = i.OrderItem!.Vehicle!.Transmission == null ? null
                        : i.OrderItem!.Vehicle!.Transmission.ParamName,

                    OwnershipTypeId = i.OrderItem!.Vehicle!.OwnershipTypeId,
                    OwnershipTypeName = i.OrderItem!.Vehicle!.OwnershipType == null ? null
                        : i.OrderItem!.Vehicle!.OwnershipType.ParamName,

                })
                  .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<MobileDamageNoteDto>?> GetMobileDamageNotes(CancellationToken ct = default)
        {
            return await context.MasterInspectionDamageNotes
                .AsNoTracking()
                .Select(x => new MobileDamageNoteDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    SizeCode = x.SizeCode,
                    Description = x.Description
                })
                .ToListAsync(ct);
        }

        public async Task<InspectionEn?> GetMobileInspection(long id, CancellationToken ct)
        {
            return await context.Inspections
                .Include(x => x.OrderItem!).ThenInclude(x => x.Order)
                .Include(x => x.OrderItem!).ThenInclude(x => x.Vehicle)
                .SingleOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<InspectionOrderAssignmentEn?> GetMobileAssignment(long assignmentId, CancellationToken ct)
        {
            return await context.InspectionOrderAssignments.FirstOrDefaultAsync(x => x.Id == assignmentId, ct);
        }

        public void AddResultRange(IEnumerable<InspectionResultEn> results, CancellationToken ct = default)
        {
            context.InspectionResults.AddRange(results);
        }

        public void AddDamageResultRange(IEnumerable<InspectionDamageResultEn> damageResults, CancellationToken ct)
        {
            context.InspectionDamageResults.AddRange(damageResults);
        }

        public void AddResultFileRange(IEnumerable<InspectionResultFileEn> resultFiles, CancellationToken ct = default)
        {
            context.InspectionResultFiles.AddRange(resultFiles);
        }

        public void AddDamageResultFileRange(IEnumerable<InspectionDamageResultFileEn> damageFiles, CancellationToken ct = default)
        {
            context.InspectionDamageResultFiles.AddRange(damageFiles);
        }

        public void AddSubmissionFileRange(IEnumerable<InspectionSubmissionFileEn> submissionFiles, CancellationToken ct = default)
        {
            context.inspectionSubmissionFiles.AddRange(submissionFiles);
        }

        public async Task<List<InspectionSubmissionFileEn>> GetSubmissionFiles(long id, List<long> serverFileIds, CancellationToken ct)
        {
            return await context.inspectionSubmissionFiles
                .Where(x =>
                    x.InspectionId == id &&
                    serverFileIds.Contains(x.Id))
                .ToListAsync(ct);
        }

        public async Task<List<InspectionResultFileEn>> GetResultFilesByLocalFileIds(List<Guid> localFileIds, CancellationToken ct)
        {
            return await context.InspectionResultFiles
                .Where(x => x.LocalFileId.HasValue && localFileIds.Contains(x.LocalFileId.Value))
                .ToListAsync(ct);
        }

        public async Task<List<InspectionDamageResultFileEn>> GetDamageResultFilesByLocalFileIdsAsync(List<Guid> localFileIds, CancellationToken ct)
        {
            return await context.InspectionDamageResultFiles
                .Where(x => x.LocalFileId.HasValue && localFileIds.Contains(x.LocalFileId.Value))
                .ToListAsync(ct);
        }

        public async Task<List<InspectionSubmissionFileEn>> GetSubmissionFilesByInspectionId(long inspectionId, CancellationToken ct = default)
        {
            return await context.inspectionSubmissionFiles
                .AsNoTracking()
                .Where(x => x.InspectionId == inspectionId)
                .OrderBy(x => x.Id)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<InspectionResultFileEn>> GetResultFiles(long id, long resultId, CancellationToken ct = default)
        {
            return await context.InspectionResultFiles
                .AsNoTracking()
                .Where(x =>
                    x.Result != null &&
                    x.Result.InspectionId == id &&
                    x.Result.Id == resultId)
                .OrderBy(x => x.SortNo)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<InspectionDamageResultEn>> GetDamageResults(long id, CancellationToken ct = default)
        {
            return await context.InspectionDamageResults
                .AsNoTracking()
                .Where(x => x.InspectionId == id)
                .Include(x => x.FormItem)
                    .ThenInclude(x => x!.Item)
                        .ThenInclude(x => x!.DamageArea)
                .Include(x => x.NoteName)
                .Include(x => x.Files)
                .ToListAsync(ct);
        }

        public async Task<InspectionEn?> GetInspectionById(long id, CancellationToken ct = default)
        {
            return await context.Inspections.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<InspectionScoringEn> CreateScoring(long inspectionId, string username, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            var connection = context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = context.Database
                .CurrentTransaction!
                .GetDbTransaction();

            command.CommandText = """
                INSERT INTO inspection_scoring
                (
                    inspection_id,
                    scoring_no,
                    status_id,
                    created_at,
                    created_by
                )
                SELECT
                    @inspectionId,
                    COALESCE(MAX(scoring_no), 0) + 1,
                    @statusId,
                    @now,
                    @username
                FROM inspection_scoring
                WHERE inspection_id = @inspectionId
                RETURNING *;
                """;

            var parameters = new Dictionary<string, object>
            {
                ["inspectionId"] = inspectionId,
                ["statusId"] = InspectionStatus.UNDER_SCORING,
                ["now"] = now,
                ["username"] = username
            };

            foreach (var item in parameters)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = item.Key;
                parameter.Value = item.Value;
                command.Parameters.Add(parameter);
            }

            await using var reader = await command.ExecuteReaderAsync(ct);

            if (!await reader.ReadAsync(ct))
                throw new InvalidOperationException("Failed to create scoring.");

            return new InspectionScoringEn
            {
                Id = reader.GetInt64(reader.GetOrdinal("id")),
                InspectionId = reader.GetInt64(reader.GetOrdinal("inspection_id")),
                ScoringNo = reader.GetInt32(reader.GetOrdinal("scoring_no")),
                StatusId = reader.GetInt64(reader.GetOrdinal("status_id")),
                CreatedAt = reader.GetFieldValue<DateTime>(reader.GetOrdinal("created_at")),
                CreatedBy = reader.GetString(reader.GetOrdinal("created_by"))
            };
        }

        public async Task<InspectionScoringEn?> GetActiveScoring(long inspectionId, CancellationToken ct = default)
        {
            return await context.InspectionScorings
                .Where(x =>
                    x.InspectionId == inspectionId &&
                    x.StatusId == InspectionStatus.UNDER_SCORING)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<InspectionScoringEn?> GetPendingApprovalScoring(long inspectionId, CancellationToken ct = default)
        {
            return await context.InspectionScorings
                .Where(x =>
                    x.InspectionId == inspectionId &&
                    x.StatusId == InspectionStatus.AWAITING_APPROVAL)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<InspectionScoringEn?> GetApproveScoring(long inspectionId, CancellationToken ct = default)
        {
            return await context.InspectionScorings
                .Where(x =>
                    x.InspectionId == inspectionId &&
                    x.StatusId == InspectionStatus.APPROVED)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<InspectionEn?> GetInspForUpdate(long id, CancellationToken ct = default)
        {
            var connection = context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = context.Database
                .CurrentTransaction!
                .GetDbTransaction();

            command.CommandText = """ SELECT id FROM inspections WHERE id = @id FOR UPDATE """;

            var parameter = command.CreateParameter();
            parameter.ParameterName = "id";
            parameter.Value = id;

            command.Parameters.Add(parameter);

            var result = await command.ExecuteScalarAsync(ct);

            if (result is null)
                return null;

            return await context.Inspections
                .Include(x => x.OrderItem!)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<InspectionEn?> GetInspForApproval(long id, CancellationToken ct = default)
        {
            var connection = context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = context.Database
                .CurrentTransaction!
                .GetDbTransaction();

            command.CommandText = """ SELECT id FROM inspections WHERE id = @id FOR UPDATE """;

            var parameter = command.CreateParameter();
            parameter.ParameterName = "id";
            parameter.Value = id;

            command.Parameters.Add(parameter);

            var result = await command.ExecuteScalarAsync(ct);

            if (result is null)
                return null;

            return await context.Inspections
                .Include(x => x.OrderItem)
                    .ThenInclude(x => x!.Order)
                        .ThenInclude(x => x!.Customer)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<IReadOnlyList<InspectionHistoryDto>> GetHistories(long inspectionId, CancellationToken ct = default)
        {
            return await context.InspectionStatusHistories
                .AsNoTracking()
                .Where(x => x.InspectionId == inspectionId)
                .Select(x => new InspectionHistoryDto
                {
                    Id = x.Id,
                    FromStatus = x.FromStatus == null ? null : x.FromStatus.ParamName,
                    ToStatus = x.ToStatus == null ? null : x.ToStatus.ParamName,
                    ActionAt = x.CreatedAt,
                    ActionBy = x.CreatedBy,
                    ActionNote = x.CreatedNote
                })
                .OrderByDescending(x => x.Id)
                .ToListAsync(ct);
        }

        private static (string Symbol, string Class) MapReportDocumentStatus(string? value)
        {
            return value switch
            {
                "AVAILABLE" => ("●", "status-ok"),
                "NOT_AVAILABLE" => ("▲", "status-attention"),
                "NOT_APPLICABLE" => ("⊘", "status-unavailable"),
                _ => ("—", "")
            };
        }

        private static (string Symbol, string Class) MapReportStatus(string? value)
        {
            return value switch
            {
                "OK" => ("●", "status-ok"),
                "PROBLEM" => ("▲", "status-attention"),
                "NOT_AVAILABLE" => ("⊘", "status-unavailable"),
                _ => ("—", "")
            };
        }

        public async Task<InspectionReportDocument> GetReportDocuments(long inspectionId, long formId, CancellationToken ct = default)
        {
            var items = await context.MasterInspectionFormItems
                .AsNoTracking()
                .Where(x => x.FormId == formId && x.GroupId == 3)
                .Select(x => new
                {
                    x.Item!.Id,
                    x.Item!.Name,
                    Result = x.Results
                    .Where(r => r.InspectionId == inspectionId)
                    .Select(r => new
                    {
                        r.Value,
                        r.Note
                    })
                    .FirstOrDefault()
                })
                .ToListAsync(ct);

            return new InspectionReportDocument
            {
                Items = items.ToDictionary(
                    x => x.Id,
                    x =>
                    {
                        var status = MapReportDocumentStatus(x.Result?.Value);

                        return new InspectionReportItem
                        {
                            Id = x.Id,
                            Name = x.Name,
                            StatusSymbol = status.Symbol,
                            StatusClass = status.Class
                        };
                    }),

                Note = string.Join(" · ",
                    items
                        .Select(x => x.Result?.Note)
                        .Where(note => !string.IsNullOrWhiteSpace(note))
                        .Select(note => note!.Trim()))
            };
        }

        public async Task<InspectionReportTires> GetReportTires(long inspectionId, long formId, CancellationToken ct = default)
        {
            var items = await context.MasterInspectionFormItems
                .AsNoTracking()
                .Where(x =>
                    x.FormId == formId &&
                    x.GroupId == 1 &&
                    x.SectionId == 4 &&
                    x.ItemId == 101)
                .Select(x => new
                {
                    x.Item!.Id,
                    x.Item!.Name,
                    x.SubsectionId,
                    Result = x.Results
                    .Where(r => r.InspectionId == inspectionId)
                    .Select(r => new
                    {
                        ParamName = context.MasterParameters
                            .Where(p => p.Id.ToString() == r.Value)
                            .Select(p => p.ParamName)
                            .FirstOrDefault(),
                    })
                    .FirstOrDefault()
                })
                .ToListAsync(ct);

            InspectionReportTireItem MapTireItem(int subsectionId)
            {
                var item = items.FirstOrDefault(x => x.SubsectionId == subsectionId);

                return new InspectionReportTireItem
                {
                    VelgType = item?.Result?.ParamName ?? "-",
                    StatusSymbol = "●",
                    StatusClass = "status-ok"
                };
            }

            return new InspectionReportTires
            {
                FrontLeft = MapTireItem(28),
                RearLeft = MapTireItem(12),
                FrontRight = MapTireItem(10),
                RearRight = MapTireItem(11),
                Note = ""
            };
        }

        public async Task<InspectionReportPoints> GetReportPoints(long inspectionId, long formId, CancellationToken ct)
        {
            var sectionIds = new long[] { 1, 2, 3, 5, 6 };

            var items = await context.MasterInspectionFormItems
                .AsNoTracking()
                .Where(x =>
                    x.FormId == formId &&
                    x.GroupId == 1 &&
                    x.IsActive &&
                    sectionIds.Contains(x.SectionId))
                .Select(x => new
                {
                    x.Item!.Id,
                    x.Item!.Name,
                    x.SectionId,
                    x.SubsectionId,
                    Result = x.Results
                    .Where(r => r.InspectionId == inspectionId)
                    .Select(r => new
                    {
                        r.Value,
                        r.Note
                    })
                    .FirstOrDefault()
                })
                .ToListAsync(ct);

            return new InspectionReportPoints
            {
                Items = items.ToDictionary(
                    x => x.Id,
                    x =>
                    {
                        var status = MapReportStatus(x.Result?.Value);

                        return new InspectionReportPointItem
                        {
                            Id = x.Id,
                            Name = x.Name,
                            StatusSymbol = status.Symbol,
                            StatusClass = status.Class
                        };
                    }),

                Notes = items
                    .Where(x => !string.IsNullOrWhiteSpace(x.Result?.Note))
                    .GroupBy(x => x.SectionId)
                    .ToDictionary(
                        g => g.Key,
                        g => (string?)string.Join(" · ",
                            g.Select(x => x.Result!.Note!.Trim()).Distinct())
                    )
            };
        }

        public async Task<List<InspectionReportPhotoDto>> GetReportVehiclePhotos(long inspectionId, long formId, CancellationToken ct = default)
        {
            return await context.MasterInspectionFormItems
                .AsNoTracking()
                .Where(x => x.FormId == formId && x.GroupId == 4)
                .SelectMany(x => x.Results
                    .Where(r => r.InspectionId == inspectionId)
                    .Select(r => new InspectionReportPhotoDto
                    {
                        Caption = x.Item!.Name,
                        SortOrder = x.Item.RptSortNo ?? 0,
                        StorageKey = r.Files
                            .OrderBy(f => f.SortNo)
                            .Select(f => f.ObjectKey)
                            .FirstOrDefault() ?? string.Empty
                    }))
                .Where(x => x.StorageKey != string.Empty)
                .OrderBy(x => x.SortOrder)
                .ToListAsync(ct);
        }

        public async Task<List<InspectionReportPhotoDto>> GetReportDamagePhotos(long inspectionId, long formId, CancellationToken ct = default)
        {
            return await context.InspectionDamageResults
                .AsNoTracking()
                .Where(x =>
                    x.InspectionId == inspectionId &&
                    x.FormItem!.FormId == formId)
                .Select(x => new InspectionReportPhotoDto
                {
                    Caption = $"{x.FormItem!.Item!.DamageArea!.ParamName} · {x.NoteName!.Name}",
                    SortOrder = x.FormItem.Item.RptSortNo ?? 0,
                    StorageKey = x.Files
                        .OrderBy(f => f.SortNo)
                        .Select(f => f.ObjectKey)
                        .FirstOrDefault()
                })
                .Where(x => x.StorageKey != null && x.StorageKey != string.Empty)
                .OrderBy(x => x.SortOrder)
                .ToListAsync(ct);
        }

        public async Task<InspectionResultEn?> GetInspItemForUpdate(long id, long itemId, CancellationToken ct)
        {
            var connection = context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = context.Database
                .CurrentTransaction!
                .GetDbTransaction();

            command.CommandText = """
                SELECT id
                FROM inspection_results
                WHERE inspection_id = @id
                  AND id = @itemId
                FOR UPDATE
                """;

            var inspectionParam = command.CreateParameter();
            inspectionParam.ParameterName = "id";
            inspectionParam.Value = id;
            command.Parameters.Add(inspectionParam);

            var itemParam = command.CreateParameter();
            itemParam.ParameterName = "itemId";
            itemParam.Value = itemId;
            command.Parameters.Add(itemParam);

            var result = await command.ExecuteScalarAsync(ct);

            if (result is null)
                return null;

            return await context.InspectionResults
                .Include(x => x.Inspection).ThenInclude(x => x!.OrderItem)
                .FirstOrDefaultAsync(x => x.Id == itemId && x.InspectionId == id,ct);
        }

        public async Task<InspectionResultEn?> GetInspItemPhotoForUpdate(long id, long itemId, CancellationToken ct = default)
        {
            var connection = context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = context.Database
                .CurrentTransaction!
                .GetDbTransaction();

            command.CommandText = """
                SELECT id
                FROM inspection_results
                WHERE inspection_id = @id
                  AND id = @itemId
                FOR UPDATE
                """;

            var inspectionParam = command.CreateParameter();
            inspectionParam.ParameterName = "id";
            inspectionParam.Value = id;
            command.Parameters.Add(inspectionParam);

            var itemParam = command.CreateParameter();
            itemParam.ParameterName = "itemId";
            itemParam.Value = itemId;
            command.Parameters.Add(itemParam);

            var result = await command.ExecuteScalarAsync(ct);

            if (result is null)
                return null;

            return await context.InspectionResults
                .Include(x => x.Inspection)
                    .ThenInclude(x => x!.OrderItem)
                .Include(x => x.Files
                    .OrderBy(f => f.SortNo)
                    .Take(1))
                .FirstOrDefaultAsync(
                    x => x.Id == itemId && x.InspectionId == id,
                    ct);
        }

        public async Task<InspectionSubmissionFileEn?> GetSubmissinFile(long inspectionId, string objectKey, CancellationToken ct = default)
        {
            return await context.inspectionSubmissionFiles
                .FirstOrDefaultAsync(x => 
                    x.InspectionId == inspectionId && x.ObjectKey == objectKey, 
                    ct);
        }

        public async Task<InspectionResultFileEn?> GetInspItemPhoto(long itemId, CancellationToken ct = default)
        {
            return await context.InspectionResultFiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ResultId == itemId, ct);
        }

        public async Task<InspectionDamageResultFileEn?> GetInspDamagePhoto(long damageId, CancellationToken ct = default)
        {
            return await context.InspectionDamageResultFiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ResultId == damageId, ct);
        }

        public async Task<IReadOnlyList<DamageNoteDto>> GetDamageNotes(CancellationToken ct = default)
        {
            return await context.MasterInspectionDamageNotes
                .AsNoTracking()
                .Select(x => new DamageNoteDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    SizeCode = x.SizeCode,
                    Description = x.Description
                })
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<FilterOptionDto>> GetDamageAreaItems(long id, long areaId, CancellationToken ct = default)
        {
            var formId = await context.Inspections
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => x.OrderItem!.InspectionFormId)
                .FirstOrDefaultAsync(ct);

            return await context.MasterInspectionFormItems
                .AsNoTracking()
                .Where(x =>
                    x.FormId == formId &&
                    x.IsActive &&
                    x.Item!.DamageAreaId == areaId)
                .OrderBy(x => x.GroupSortNo)
                    .ThenBy(x => x.SectionSortNo)
                    .ThenBy(x => x.SubsectionSortNo)
                    .ThenBy(x => x.ItemSortNo)
                .Select(x => new FilterOptionDto
                {
                    Id = x.Id,
                    Name = x.Item!.Name
                })
                .ToListAsync(ct);
        }

        public async Task<bool> ExistsDamageItem(long id, long formId, long damageAreaId, long damageItemId, CancellationToken ct = default)
        {
            return await context.MasterInspectionFormItems
                .AsNoTracking()
                .AnyAsync(x =>
                    x.FormId == formId &&
                    x.IsActive &&
                    x.Id == damageItemId &&
                    x.Item!.DamageAreaId == damageAreaId,
                    ct);
        }

        public async Task<bool> ExistsDamageNote(long damageNoteId, CancellationToken ct = default)
        {
            return await context.MasterInspectionDamageNotes
                .Where(x => x.Id == damageNoteId)
                .AnyAsync(ct);
        }

        public void AddDamageResult(InspectionDamageResultEn inspectionDamageResultEn)
        {
            context.InspectionDamageResults.Add(inspectionDamageResultEn);
        }

        public void AddDamageFile(InspectionDamageResultFileEn inspectionDamageResultFileEn)
        {
            context.InspectionDamageResultFiles.Add(inspectionDamageResultFileEn);
        }

        public void AddSubmissionFile(InspectionSubmissionFileEn inspectionSubmissionFileEn)
        {
            context.inspectionSubmissionFiles.Add(inspectionSubmissionFileEn);
        }

        public async Task<InspectionDamageResultEn?> GetDamageForUpdate(long id,long damageId,CancellationToken ct = default)
        {
            var connection = context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = context.Database.CurrentTransaction!.GetDbTransaction();

            command.CommandText = """
                SELECT id
                FROM inspection_damage_results
                WHERE inspection_id = @id
                  AND id = @damageId
                FOR UPDATE
                """;

            var idParam = command.CreateParameter();
            idParam.ParameterName = "id";
            idParam.Value = id;
            command.Parameters.Add(idParam);

            var damageIdParam = command.CreateParameter();
            damageIdParam.ParameterName = "damageId";
            damageIdParam.Value = damageId;
            command.Parameters.Add(damageIdParam);

            var result = await command.ExecuteScalarAsync(ct);

            if (result is null)
                return null;

            return await context.InspectionDamageResults
                .Include(x => x.Inspection)
                    .ThenInclude(x => x!.OrderItem)
                .Include(x => x.Files)
                .FirstOrDefaultAsync(
                    x => x.Id == damageId && x.InspectionId == id,
                    ct);
        }

        public async Task<InspectionEn?> GetInspVehicleForUpdate(long id,long vehicleId, CancellationToken ct = default)
        {
            var connection = context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = context.Database.CurrentTransaction!.GetDbTransaction();

            command.CommandText = """
                SELECT id
                FROM inspections
                WHERE id = @id
                  AND order_item_id IN (
                      SELECT id
                      FROM inspection_order_items
                      WHERE vehicle_id = @vehicleId
                  )
                FOR UPDATE
                """;

            var idParam = command.CreateParameter();
            idParam.ParameterName = "id";
            idParam.Value = id;
            command.Parameters.Add(idParam);

            var vehicleIdParam = command.CreateParameter();
            vehicleIdParam.ParameterName = "vehicleId";
            vehicleIdParam.Value = vehicleId;
            command.Parameters.Add(vehicleIdParam);

            var result = await command.ExecuteScalarAsync(ct);

            if (result is null)
                return null;

            return await context.Inspections
                .Include(x => x.OrderItem)
                    .ThenInclude(x => x!.Vehicle)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<VehicleEn?> GetInspVehiclePhoto(long id, long vehicleId, CancellationToken ct)
        {
            return await context.Inspections
                .AsNoTracking()
                .Where(x =>
                    x.Id == id &&
                    x.OrderItem != null &&
                    x.OrderItem.VehicleId == vehicleId)
                .Select(x => x.OrderItem!.Vehicle)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<InspectionEmailLogEn?> GetEmailLogForUpdate(long inspectionId, CancellationToken ct = default)
        {
            var connection = context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.Transaction = context.Database.CurrentTransaction!.GetDbTransaction();

            command.CommandText = """
                SELECT id
                FROM inspection_email_logs
                WHERE inspection_id = @inspectionId
                FOR UPDATE
                """;

            var parameter = command.CreateParameter();
            parameter.ParameterName = "inspectionId";
            parameter.Value = inspectionId;
            command.Parameters.Add(parameter);

            var result = await command.ExecuteScalarAsync(ct);

            if (result is null)
                return null;

            var id = Convert.ToInt64(result);

            return await context.InspectionEmailLogs
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public void AddEmailAttempt(InspectionEmailAttemptEn entity)
        {
            context.InspectionEmailAttempts.Add(entity);
        }

        public async Task ResetEmailLog(long inspectionId,string username,string recipientEmail,CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            var emailLog = await context.InspectionEmailLogs
                .FirstOrDefaultAsync(x => x.InspectionId == inspectionId, ct);

            if (emailLog is null)
            {
                emailLog = new InspectionEmailLogEn
                {
                    InspectionId = inspectionId,
                    RecipientEmail = recipientEmail,
                    Status = EmailStatus.READY,
                    AttemptCount = 0,
                    MaxAttempts = 5,
                    CycleNo = 1,
                    ResetAt = now,
                    ResetBy = username,
                    CreatedAt = now
                };

                context.InspectionEmailLogs.Add(emailLog);
                return;
            }

            emailLog.RecipientEmail = recipientEmail;
            emailLog.Status = EmailStatus.READY;
            emailLog.AttemptCount = 0;
            emailLog.CycleNo++;
            emailLog.LastAttemptAt = null;
            emailLog.SentAt = null;
            emailLog.SentBy = null;
            emailLog.LastError = null;
            emailLog.ResetAt = now;
            emailLog.ResetBy = username;
            emailLog.UpdatedAt = now;
        }

        public async Task<InspectionEn?> GetInspectionForSendReport(long id, CancellationToken ct = default)
        {
            return await context.Inspections
                .AsNoTracking()
                .Include(x => x.OrderItem)
                    .ThenInclude(x => x!.Vehicle)
                        .ThenInclude(x => x!.Brand)
                .Include(x => x.OrderItem)
                    .ThenInclude(x => x!.Vehicle)
                        .ThenInclude(x => x!.Model)
                .Include(x => x.OrderItem)
                    .ThenInclude(x => x!.Order)
                        .ThenInclude(x => x!.Customer)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<InspectionEmailAttemptEn?> GetEmailAttempt(long id,CancellationToken ct = default)
        {
            return await context.InspectionEmailAttempts.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<string> CreatePublicAccessToken(long inspectionId,string username,CancellationToken ct = default)
        {
            var token = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();

            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();

            context.InspectionPublicAccesses.Add(new InspectionPublicAccessEn
            {
                InspectionId = inspectionId,
                TokenHash = tokenHash,
                Status = PublicAccessStatus.PENDING,
                ExpiresAt = null,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = username
            });

            await context.SaveChangesAsync(ct);

            return token;
        }

        public async Task ActivatePublicAccessToken(long inspectionId, string token, string username,CancellationToken ct = default)
        {
            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();

            var now = DateTime.UtcNow;

            var pending = await context.InspectionPublicAccesses
                .FirstOrDefaultAsync(x =>
                    x.InspectionId == inspectionId &&
                    x.TokenHash == tokenHash &&
                    x.Status == PublicAccessStatus.PENDING, ct);

            if (pending is null)
                throw new BusinessException(400, "Token akses tidak valid.");

            var activeTokens = await context.InspectionPublicAccesses
                .Where(x =>
                    x.InspectionId == inspectionId &&
                    x.Status == PublicAccessStatus.ACTIVE)
                .ToListAsync(ct);

            foreach (var access in activeTokens)
            {
                access.Status = PublicAccessStatus.REVOKED;
                access.RevokedAt = now;
                access.RevokedBy = username;
            }

            pending.Status = PublicAccessStatus.ACTIVE;
        }

        public async Task<InspectionPublicAccessEn?> GetPublicAccessByTokenHash(string tokenHash, CancellationToken ct)
        {
            return await context.InspectionPublicAccesses
                .AsNoTracking()
                .Include(x => x.Inspection)
                .FirstOrDefaultAsync(
                    x => x.TokenHash == tokenHash,
                    ct);
        }

        public async Task<InspectionEmailLogEn?> GetSendReport(long id, CancellationToken ct)
        {
            return await context.InspectionEmailLogs
                .AsNoTracking()
                .Where(x => x.InspectionId == id)
                .OrderByDescending(x => x.SentAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<int> CountRevisionsAsync(long id, CancellationToken ct = default)
        {
            return await context.inspectionRevisionHistories.CountAsync(x => x.InspectionId == id, ct);
        }

        public void AddRevisionHistory(InspectionRevisionHistoryEn inspectionRevisionHistoryEn)
        {
            context.inspectionRevisionHistories.Add(inspectionRevisionHistoryEn);
        }

        public void AddResultFile(InspectionResultFileEn inspectionResultFileEn)
        {
            context.InspectionResultFiles.Add(inspectionResultFileEn);
        }
    }
}
