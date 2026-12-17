using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.Common;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionScoringConfiguration : BaseAuditCreatedEntityConfiguration<InspectionScoringEn>
    {
        public override void Configure(EntityTypeBuilder<InspectionScoringEn> builder)
        {
            base.Configure(builder);

            builder.ToTable("inspection_scoring", "public");

            builder.Property(x => x.InspectionId).HasColumnName("inspection_id");
            builder.Property(x => x.ScoringNo).HasColumnName("scoring_no");
            builder.Property(x => x.StatusId).HasColumnName("status_id");
            builder.Property(x => x.Score).HasColumnName("score");
            builder.Property(x => x.Grade).HasColumnName("grade");
            builder.Property(x => x.InteriorGrade).HasColumnName("interior_grade");
            builder.Property(x => x.ExteriorGrade).HasColumnName("exterior_grade");
            builder.Property(x => x.EngineGrade).HasColumnName("engine_grade");

            builder.Property(x => x.ScoredAt).HasColumnName("scored_at");
            builder.Property(x => x.ScoredBy).HasColumnName("scored_by");
            builder.Property(x => x.ScoredNote).HasColumnName("scored_note");

            builder.Property(x => x.ApprovedAt).HasColumnName("approved_at");
            builder.Property(x => x.ApprovedBy).HasColumnName("approved_by");
            builder.Property(x => x.ApprovalNote).HasColumnName("approval_note");
        }
    }
}
