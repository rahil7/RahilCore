using RahilCore.Application.Common.DTOs;

namespace RahilCore.Application.Features.Inspections.DTOs
{
    public sealed class InspectionScoringDamageDto
    {
        public long Id { get; set; }
        public long InspectionId { get; set; }
        public long FormItemId { get; set; }
        public string? FormItemName { get; set; }
        public string SourceType { get; set; } = string.Empty;

        public long? DamageAreaId { get; set; }
        public string? DamageAreaName { get; set; }

        public long NoteId { get; set; }
        public string? NoteName { get; set; }
        public string? Note { get; set; }
        public List<FileAccessDto>? Photos { get; set; }
        public bool IsActive { get; set; }
    }
}
