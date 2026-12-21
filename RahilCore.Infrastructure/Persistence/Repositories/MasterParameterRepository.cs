using Microsoft.EntityFrameworkCore;
using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.MasterParameters;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Masters.DTOs;
using RahilCore.Domain.Entities;
using RahilCore.Infrastructure.Persistence.DbContext;

namespace RahilCore.Infrastructure.Persistence.Repositories
{
    public sealed class MasterParameterRepository(RahilCoreDbContext context) : IMasterParameterRepository
    {
        public async Task<bool> ExistsAsync(long id, string paramType, CancellationToken ct = default)
        {
            return await context.MasterParameters.AnyAsync(x => x.ParamType==paramType && x.Id == id, ct);
        }

        public async Task<MasterParameterEn?> GetByIdAsync(long id,string paramType,CancellationToken ct = default)
        {
            return await context.MasterParameters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.ParamType == paramType,ct);
        }

        public async Task<IReadOnlyList<MasterParameterEn>> GetByParamGroups(string paramGroup, CancellationToken ct)
        {
            return await context.MasterParameters
                .AsNoTracking()
                .Where(x => x.IsActive && x.ParamGroup == paramGroup)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<FilterOptionDto>> GetFilterOptions(string paramType, CancellationToken ct = default)
        {
            return await context.MasterParameters
                .AsNoTracking()
                .Where(x => x.IsActive && x.ParamType == paramType)
                .OrderBy(x => x.SortOrder)
                .Select(x => new FilterOptionDto
                {
                    Id = x.Id,
                    Name = x.ParamName ?? "-"
                })
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<FilterOptionDto>> GetFilterTireBrands(CancellationToken ct = default)
        {
            return await context.MasterTires
                .AsNoTracking()
                .Where(x => x.IsActive)
                .Select(x => new FilterOptionDto
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<MobileMasterParamDto>> GetMobileMasterParams(CancellationToken ct)
        {
            return await context.MasterParameters
                .AsNoTracking()
                .Where(x => x.IsActive && x.IsMobile)
                .Select(x => new MobileMasterParamDto
                {
                    Id = x.Id,
                    Type = x.ParamType,
                    Code = x.ParamCode,
                    Name = x.ParamName,
                    Value = x.ParamValue,
                    Description = x.Description
                })
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<MobileMasterTireDto>> GetMobileMasterTires(CancellationToken ct = default)
        {
            return await context.MasterTires
                .AsNoTracking()
                .Where(x => x.IsActive)
                .Select(x => new MobileMasterTireDto
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync(ct);
        }
    }
}
