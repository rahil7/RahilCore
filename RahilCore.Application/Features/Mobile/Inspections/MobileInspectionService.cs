using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Request;

namespace RahilCore.Application.Features.Mobile.Inspections
{
    public sealed class MobileInspectionService(IInspectionRepository inspectionRepo) : IMobileInspectionService
    {
        public async Task<IReadOnlyList<MobileInspectionListDto>> GetInspections(string username, CancellationToken ct)
        {
            return await inspectionRepo.GetMobileInspections(username,ct);
        }

        public Task<long> Submit(long id, InspectionSubmitRequest request, string username, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
