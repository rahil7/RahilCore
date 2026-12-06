using RahilCore.Application.Abstractions.Persistence;
using RahilCore.Application.Common.Constants;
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

        public async Task<long> Submit(long id, long assignmentId, InspectionSubmitRequest request, string username, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var inspection = await inspectionRepo.GetMobileInspection(id, ct);

            if(inspection is null)
            {
                return 0;
            }

            if (inspection.OrderItem!.Order!.StatusId != OrderStatus.INSPECTOR_ASSIGNED)
            {
                return 0;
            }

            if(inspection.StatusId == InspectionStatus.AWAITING_PHOTO || inspection.StatusId == InspectionStatus.SUBMITED)
            {
                //success > langsung submit photo aja
                return 0;
            }

            var assignment = await inspectionRepo.GetMobileAssignment(assignmentId, ct);

            if (assignment is null)
            {   //assigmnet tidak di temukan
                return 0;
            }

            if(assignment.InspectorUsername != username)
            {
                //sudah di reassign
                return 0;
            }


            var now = DateTime.UtcNow;
            var note = request.Note?.Trim();

            await uow.BeginTransactionAsync(ct);

            try
            {
                inspection.StatusId = InspectionStatus.AWAITING_PHOTO;
                inspection.StartedAt= request.StartedAt;
                inspection.SubmittedAt = request.SubmittedAt;
                inspection.ReceivedAt = now;
                inspection.SubmittedBy = username;
                inspection.IsOptimal = request.IsOptimal;
                inspection.IsRepaint = request.IsRepaint;
                inspection.IsTestDrive = request.IsTestDrive;
                inspection.InspectionNote = request.Note;

                return inspection.Id;
            }
            catch (Exception)
            {

                await uow.RollbackAsync(CancellationToken.None);
                throw;
            }
           
        }
    }
}
