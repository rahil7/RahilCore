using RahilCore.Domain.Entities.Common;

namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionDamageResultEn : BaseMasterEntity
    {
        public long InspectionId { get; set; }
        public long FormItemId { get; set; }
        public long NoteId { get; set; }
        public string? Note { get; set; }
    }
}
