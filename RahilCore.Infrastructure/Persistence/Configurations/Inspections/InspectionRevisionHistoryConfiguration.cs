using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Application.Features.Customers;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionRevisionHistoryConfiguration : IEntityTypeConfiguration<InspectionRevisionHistoryEn>
    {
        public void Configure(EntityTypeBuilder<InspectionRevisionHistoryEn> builder)
        {
            builder.ToTable("inspection_revision_histories", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.InspectionId)
                .HasColumnName("inspection_id")
                .IsRequired();

            builder.Property(x => x.RevNo)
                .HasColumnName("rev_no")
                .IsRequired();

            builder.Property(x => x.PrevInspNo)
                .HasColumnName("prev_insp_no");

            builder.Property(x => x.NewInspNo)
                .HasColumnName("new_insp_no")
                .IsRequired();

            builder.Property(x => x.Note)
                .HasColumnName("note");

            builder.Property(x => x.Snapshot)
                .HasColumnName("snapshot")
                .HasColumnType("jsonb");

            builder.Property(x => x.CreatedBy)
                .HasColumnName("created_by")
                .HasMaxLength(100);

            builder.Property(x => x.CreatedAt)
                .HasColumnName("created_at");
        }
    }
}
