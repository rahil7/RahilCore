using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;

namespace RahilCore.Application.Features.Mobile.Inspections
{
    public sealed class MobileInspectionService(IInspectionRepository inspectionRepo) : IMobileInspectionService
    {
        public async Task<IReadOnlyList<MobileInspectionListDto>> GetInspections(string username, CancellationToken ct)
        {
            return await inspectionRepo.GetMobileInspections(username,ct);
        }
    }
}
