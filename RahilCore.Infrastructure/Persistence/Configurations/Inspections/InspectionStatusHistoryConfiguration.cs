using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Infrastructure.Persistence.Configurations.Common;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionStatusHistoryConfiguration : BaseAuditCreatedEntityConfiguration<InspectionStatusHistoryEn>
    {
        public override void Configure(EntityTypeBuilder<InspectionStatusHistoryEn> builder)
        {
            base.Configure(builder);

            builder.ToTable("inspection_status_histories", "public");

            builder.Property(x => x.InspectionId).HasColumnName("inspection_id");
            builder.HasOne(x => x.Inspection)
                .WithMany()
                .HasForeignKey(x => x.InspectionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.FromStatusId).HasColumnName("from_status_id");
            builder.HasOne(x => x.FromStatus)
                .WithMany()
                .HasForeignKey(x => x.FromStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.ToStatusId).HasColumnName("to_status_id");
            builder.HasOne(x => x.ToStatus)
                .WithMany()
                .HasForeignKey(x => x.ToStatusId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
