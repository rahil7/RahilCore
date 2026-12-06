using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Customers;
using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.MasterParameters;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Response;
using RahilCore.Application.Features.Mobile.Masters.DTOs;
using RahilCore.Application.Features.Vehicles;
using RahilCore.Infrastructure.Persistence.Configurations.MasterData;
using System.Text.Json;

namespace RahilCore.Application.Features.Mobile.Inspections
{
    public sealed class MobileMasterService(
            IMasterParameterRepository masterParameterRepo,
            IVehicleRepository vehicleRepo,
            ICustomerRepository customerRepo,
            IInspectionRepository inspectionRepo
        ) : IMobileMasterService
    {
        public async Task<IReadOnlyList<MobileCustomerDto>?> GetCustomers(CancellationToken ct = default)
        {
            return await customerRepo.GetMobileCustomerLookup(ct);
        }

        public async Task<IReadOnlyList<MobileMasterParamDto>> GetMasterParams(CancellationToken ct = default)
        {
            return await masterParameterRepo.GetMobileMasterParams(ct);
        }

        public async Task<IReadOnlyList<MobileDamageNoteDto>?> GetDamageNotes(CancellationToken ct = default)
        {
            var result = await inspectionRepo.GetMobileDamageNotes(ct);

            return result;
        }

        public async Task<MobileVehicleMasterResponse?> GetVehicles(CancellationToken ct = default)
        {
            var colors = await vehicleRepo.GetMobileColorLookup(ct);
            var brands = await vehicleRepo.GetMobileBrandLookup(ct);
            var models = await vehicleRepo.GetMobileModelLookup(ct);
            var variants = await vehicleRepo.GetMobileVariantLookup(ct);

            if(brands is null || models is null || variants is null)
            {
                return null;
            }

            return new MobileVehicleMasterResponse
            {
                Colors = colors,
                Brands = brands,
                Models = models,
                Variants = variants
            };
        }

        public async Task<IReadOnlyList<MobileFormDto>> InspectionForm(CancellationToken ct = default)
        {
            var items = await inspectionRepo.GetMobileInspectionForm(ct);

            if (items.Count == 0)
                return [];

            return items
                .GroupBy(x => new
                {
                    x.FormId,
                    FormName = x.Form!.Name
                })
                .Select(form => new MobileFormDto
                {
                    Id = form.Key.FormId,
                    Name = form.Key.FormName,

                    Groups = form
                        .GroupBy(x => new
                        {
                            x.GroupId,
                            GroupName = x.Group!.Name,
                            x.GroupSortNo
                        })
                        .OrderBy(x => x.Key.GroupSortNo)
                        .Select(group => new MobileFormGroupDto
                        {
                            Id = group.Key.GroupId,
                            Name = group.Key.GroupName,
                            SortNo = group.Key.GroupSortNo,

                            Sections = group
                                .GroupBy(x => new
                                {
                                    x.SectionId,
                                    SectionName = x.Section!.Name,
                                    x.SectionSortNo
                                })
                                .OrderBy(x => x.Key.SectionSortNo)
                                .Select(section => new MobileFormSectionDto
                                {
                                    Id = section.Key.SectionId,
                                    Name = section.Key.SectionName,
                                    SortNo = section.Key.SectionSortNo,

                                    Subsections = section
                                        .GroupBy(x => new
                                        {
                                            x.SubsectionId,
                                            SubsectionName = x.Subsection!.Name,
                                            x.SubsectionSortNo
                                        })
                                        .OrderBy(x => x.Key.SubsectionSortNo)
                                        .Select(subsection => new MobileFormSubsectionDto
                                        {
                                            Id = subsection.Key.SubsectionId,
                                            Name = subsection.Key.SubsectionName,
                                            SortNo = subsection.Key.SubsectionSortNo,

                                            Items = subsection
                                                .OrderBy(x => x.ItemSortNo)
                                                .Select(x => new MobileFormItemDto
                                                {
                                                    Id = x.Id,
                                                    Name = x.Item!.Name,
                                                    SortNo = x.ItemSortNo,
                                                    InputType = x.InputType,
                                                    Options = string.IsNullOrWhiteSpace(x.Options)
                                                        ? []
                                                        : JsonSerializer.Deserialize<IReadOnlyList<InspectionItemOptionDto>>(x.Options) ?? [],
                                                    IsRequired = x.IsRequired,
                                                    HaveNote = x.HaveNote,
                                                    HavePhoto = x.HavePhoto,
                                                    IsRequiredPhoto = x.IsRequiredPhoto,
                                                    IsDamaged = x.IsDamaged,
                                                    DamageAreaId = x.Item.DamageAreaId
                                                })
                                                .ToList()
                                        })
                                        .ToList()
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .ToList();
        }

        public async Task<IReadOnlyList<MobileMasterTierDto>> GetMasterTiers(CancellationToken ct = default)
        {
            return await masterParameterRepo.GetMobileMasterTiers(ct);
        }
    }
}
