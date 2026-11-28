using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.Common;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionApprovalHistoryConfiguration : BaseAuditCreatedEntityConfiguration<InspectionApprovalHistoryEn>
    {
        public override void Configure(EntityTypeBuilder<InspectionApprovalHistoryEn> builder)
        {
            base.Configure(builder);

            builder.ToTable("inspection_approval_history", "public");

            builder.Property(x => x.ScoringId).HasColumnName("scoring_id");
            builder.Property(x => x.StatusId).HasColumnName("status_id");
        }
    }
}
