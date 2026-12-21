using RahilCore.Domain.Entities.Common;

namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionDamageResultFileEn : BaseMasterEntity
    {
        public long ResultId { get; set; }
        public InspectionDamageResultEn? Result { get; set; }
        public Guid? LocalFileId { get; set; }
        public string FileName { get; set; } = null!;
        public string? ObjectKey { get; set; }
        public string? ContentType { get; set; }
        public long FileSize { get; set; }
        public int SortNo { get; set; }
        public DateTime? UploadedAt { get; set; }
    }
}
