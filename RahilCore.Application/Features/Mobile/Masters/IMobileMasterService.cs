using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Response;
using RahilCore.Application.Features.Mobile.Masters.DTOs;

namespace RahilCore.Application.Features.Mobile.Inspections
{
    public interface IMobileMasterService
    {
        Task<IReadOnlyList<MobileCustomerDto>?> GetCustomers(CancellationToken ct = default);
        Task<IReadOnlyList<MobileMasterParamDto>> GetMasterParams(CancellationToken ct = default);
        Task<IReadOnlyList<MobileDamageNoteDto>?> GetDamageNotes(CancellationToken ct = default);
        Task<MobileVehicleMasterResponse?> GetVehicles(CancellationToken ct = default);
        Task<IReadOnlyList<MobileFormDto>> InspectionForm(CancellationToken ct = default);
        Task<IReadOnlyList<MobileMasterTierDto>> GetMasterTiers(CancellationToken ct = default);
    }
}
