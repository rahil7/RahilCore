using RahilCore.Domain.Entities.Common;

namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionApprovalHistoryEn : BaseAuditCreatedEntity
    {
        public long ScoringId { get; set; }
        public long StatusId { get; set; }
    }
}
