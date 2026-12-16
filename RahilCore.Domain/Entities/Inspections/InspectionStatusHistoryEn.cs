using RahilCore.Domain.Entities;
using RahilCore.Domain.Entities.Common;
using RahilCore.Domain.Entities.Inspections;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionStatusHistoryEn : BaseAuditCreatedEntity
    {
        public long InspectionId { get; set; }
        public InspectionEn? Inspection { get; set; }

        public long? FromStatusId { get; set; }
        public MasterParameterEn? FromStatus { get; set; }

        public long ToStatusId { get; set; }
        public MasterParameterEn? ToStatus { get; set; }
    }
}
