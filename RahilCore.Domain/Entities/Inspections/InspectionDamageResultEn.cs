using RahilCore.Domain.Entities.Common;
using RahilCore.Domain.Entities.MasterData;
using RahilCore.Infrastructure.Persistence.Configurations.MasterData;

namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionDamageResultEn : BaseMasterEntity
    {
        public long InspectionId { get; set; }
        public InspectionEn? Inspection { get; set; }
        public long FormItemId { get; set; }
        public MasterInspectionFormItemEn? FormItem { get; set; }
        public string SourceType { get; set; } = null!;
        public long NoteId { get; set; }
        public MasterInspectionDamageNoteEn? NoteName { get; set; }
        public string? Note { get; set; }

        public ICollection<InspectionDamageResultFileEn> Files { get; set; } = new List<InspectionDamageResultFileEn>();
    }
}
