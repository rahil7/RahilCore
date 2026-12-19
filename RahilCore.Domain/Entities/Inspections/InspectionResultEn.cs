using RahilCore.Domain.Entities.Common;

namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionResultEn : BaseMasterEntity
    {
        public long InspectionId { get; set; }
        public InspectionEn? Inspection { get; set; }
        public long FormItemId { get; set; }
        public string? Value { get; set; } = null;
        public string? Note { get; set; }

        public ICollection<InspectionResultFileEn> Files { get; set; } = new List<InspectionResultFileEn>();
    }
}
