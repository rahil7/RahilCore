using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.Common;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionDamageResultConfiguration : BaseMasterEntityConfiguration<InspectionDamageResultEn>
    {
        public override void Configure(EntityTypeBuilder<InspectionDamageResultEn> builder)
        {
            base.Configure(builder);

            builder.ToTable("inspection_damage_results", "public");

            builder.Property(x => x.InspectionId).HasColumnName("inspection_id");
            builder.HasOne(x => x.Inspection)
                .WithMany()
                .HasForeignKey(x => x.InspectionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.SourceType).HasColumnName("source_type");

            builder.Property(x => x.FormItemId).HasColumnName("form_item_id");
            builder.HasOne(x => x.FormItem)
                .WithMany()
                .HasForeignKey(x => x.FormItemId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.Property(x => x.NoteId).HasColumnName("note_id");
            builder.HasOne(x => x.NoteName)
                .WithMany()
                .HasForeignKey(x => x.NoteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Note).HasColumnName("note");

            builder.HasMany(x => x.Files)
                .WithOne(x => x.Result)
                .HasForeignKey(x => x.ResultId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
