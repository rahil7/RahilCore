using RahilCore.Domain.Entities.Common;

namespace RahilCore.Domain.Entities.MasterData
{
    public sealed class MasterInspectionDamageNoteEn : BaseMasterEntity
    {
        public string Name { get; set; } = null!;
        public string SizeCode { get; set; } = null!;
        public string? Description { get; set; }
    }
}
