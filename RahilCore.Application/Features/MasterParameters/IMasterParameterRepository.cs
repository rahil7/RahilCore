using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Masters.DTOs;
using RahilCore.Domain.Entities;

namespace RahilCore.Application.Features.MasterParameters
{
    public interface IMasterParameterRepository
    {
        Task<bool> ExistsAsync(long id, string paramType, CancellationToken ct = default);
        Task<MasterParameterEn?> GetByIdAsync(long id,string paramType,CancellationToken ct = default);
        Task<IReadOnlyList<MasterParameterEn>> GetByParamGroups(string paramGroup, CancellationToken ct);
        Task<IReadOnlyList<FilterOptionDto>> GetFilterOptions(string paramType,CancellationToken ct = default);
        Task<IReadOnlyList<FilterOptionDto>> GetFilterTireBrands(CancellationToken ct = default);
        Task<IReadOnlyList<MobileMasterParamDto>> GetMobileMasterParams(CancellationToken ct = default);
        Task<IReadOnlyList<MobileMasterTireDto>> GetMobileMasterTires(CancellationToken  ct = default);
    }
}
