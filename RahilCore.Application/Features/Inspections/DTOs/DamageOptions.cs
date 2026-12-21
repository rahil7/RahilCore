using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Mastrers;

namespace RahilCore.Application.Features.Inspections.DTOs
{
    public sealed class DamageOptions
    {
        public IReadOnlyList<FilterOptionDto> DamageAreas { get; set; } = [];
        public IReadOnlyList<DamageNoteDto> DamageNotes { get; set; } = [];
    }
}
