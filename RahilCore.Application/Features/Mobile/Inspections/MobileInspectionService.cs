using RahilCore.Application.Abstractions.Persistence;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Common.Exceptions;
using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Request;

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


        public async Task<long> Submit(long id, long assignmentId, InspectionSubmitRequest request, string username,CancellationToken ct = default)
        {
            // =========================================================
            // 1. Validate Request
            // =========================================================

            ArgumentNullException.ThrowIfNull(request);

            if (string.IsNullOrWhiteSpace(username))
                throw new BusinessException(400, "User tidak valid.");

            // =========================================================
            // 2. Get Inspection
            // =========================================================

            var inspection = await inspectionRepo.GetMobileInspection(id, ct);

            if (inspection is null)
                throw new BusinessException(400, "Inspection tidak ditemukan.");

            if (inspection.OrderItem?.Order is null)
                throw new BusinessException(400, "Data order inspection tidak ditemukan.");

            var order = inspection.OrderItem.Order;

            if (order.StatusId != OrderStatus.INSPECTOR_ASSIGNED)
                throw new BusinessException(400, "Order tidak dalam status Inspector Assigned.");

            // =========================================================
            // 3. Validate Inspection Status
            // =========================================================

            if (inspection.StatusId == InspectionStatus.AWAITING_PHOTO)
            {
                // Data inspection sudah berhasil disubmit.
                // Selanjutnya hanya perlu melanjutkan proses upload foto.
                throw new BusinessException(400, "Inspection sudah disubmit. Silakan lanjutkan upload foto.");
            }

            if (inspection.StatusId == InspectionStatus.SUBMITED)
                throw new BusinessException(400, "Inspection sudah selesai disubmit.");

            // =========================================================
            // 4. Validate Assignment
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
            // 5. Validate Inspection Time
            // =========================================================

            if (request.StartedAt == default)
                throw new BusinessException(400, "Waktu mulai inspection wajib diisi.");

            if (request.SubmittedAt == default)
                throw new BusinessException(400, "Waktu submit inspection wajib diisi.");

            if (request.SubmittedAt < request.StartedAt)
                throw new BusinessException(400, "Waktu submit tidak boleh sebelum waktu mulai.");

            // =========================================================
            // 6. Validate Signature
            // =========================================================

            if (request.Signature is null)
                throw new BusinessException(400, "Signature wajib dilampirkan.");

            if (request.Signature.LocalFileId == Guid.Empty)
                throw new BusinessException(400, "LocalFileId signature tidak valid.");

            if (string.IsNullOrWhiteSpace(request.Signature.FileName))
                throw new BusinessException(400, "Nama file signature wajib diisi.");

            if (string.IsNullOrWhiteSpace(request.Signature.ContentType))
                throw new BusinessException(400, "Content type signature tidak valid.");

            if (request.Signature.FileSize <= 0)
                throw new BusinessException(400, "Ukuran file signature tidak valid.");

            // =========================================================
            // 7. Validate Items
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
            // 8. Validate Damage Items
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

                // Validate duplicate damage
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

                // MANUAL must have NoteId
                if (request.DamageItems.Any(x =>
                    x.SourceType == "MANUAL" &&
                    (!x.NoteId.HasValue || x.NoteId.Value <= 0)))
                {
                    throw new BusinessException(400, "Damage note wajib dipilih untuk damage manual.");
                }

                // INSPECTION_ITEM must not have NoteId
                if (request.DamageItems.Any(x =>
                    x.SourceType == "INSPECTION_ITEM" &&
                    x.NoteId.HasValue))
                {
                    throw new BusinessException(400, "Damage dari inspection item tidak boleh memiliki NoteId.");
                }
            }


            // =========================================================
            // 9. Validate Vehicle Photo (Optional)
            // =========================================================

            if (request.VehiclePhoto is not null)
            {
                if (request.VehiclePhoto.LocalFileId == Guid.Empty)
                    throw new BusinessException(400, "LocalFileId vehicle photo tidak valid.");

                if (string.IsNullOrWhiteSpace(request.VehiclePhoto.FileName))
                    throw new BusinessException(400, "Nama file vehicle photo wajib diisi.");

                if (string.IsNullOrWhiteSpace(request.VehiclePhoto.ContentType))
                    throw new BusinessException(400, "Content type vehicle photo tidak valid.");

                if (request.VehiclePhoto.FileSize <= 0)
                    throw new BusinessException(400, "Ukuran file vehicle photo tidak valid.");
            }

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

                vehicle.UpdatedAt = now;
                vehicle.UpdatedBy = username;

                // 2. Update inspection

                // 3. Insert inspection results

                // 4. Insert damage results

                // 5. Insert inspection result files

                // 6. Insert damage result files

                await uow.SaveChangesAsync(ct);
                await uow.CommitAsync(ct);

                return inspection.Id;
            }
            catch
            {
                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

    }
}
