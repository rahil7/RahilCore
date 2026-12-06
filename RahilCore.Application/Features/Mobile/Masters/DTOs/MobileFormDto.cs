using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Mobile.Masters.DTOs.Common;

namespace RahilCore.Application.Features.Mobile.Masters.DTOs
{
    public sealed class MobileFormDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public IReadOnlyList<MobileFormGroupDto> Groups { get; set; } = [];
    }

    public sealed class MobileFormGroupDto : BaseMobileInspectionForm
    {
        public IReadOnlyList<MobileFormSectionDto> Sections { get; set; } = [];
    }

    public sealed class MobileFormSectionDto : BaseMobileInspectionForm
    {
        public IReadOnlyList<MobileFormSubsectionDto> Subsections { get; set; } = [];
    }

    public sealed class MobileFormSubsectionDto : BaseMobileInspectionForm
    {
        public IReadOnlyList<MobileFormItemDto> Items { get; set; } = [];
    }

    public sealed class MobileFormItemDto : BaseMobileInspectionForm
    {
        public string InputType { get; set; } = null!;
        public IReadOnlyList<InspectionItemOptionDto> Options { get; set; } = [];
        public bool IsRequired { get; set; }
        public bool HaveNote { get; set; }
        public bool HavePhoto { get; set; }
        public bool IsRequiredPhoto { get; set; }
        public bool IsDamaged { get; set; }
        public long DamageAreaId { get; set; }
    }
}
