using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.MasterData;
using RahilCore.Infrastructure.Persistence.Configurations.Common;

namespace RahilCore.Infrastructure.Persistence.Configurations.MasterData
{
    public sealed class MasterInspectionItemConfiguration : BaseMasterEntityConfiguration<MasterInspectionItemEn>
    {
        public override void Configure(EntityTypeBuilder<MasterInspectionItemEn> builder)
        {
            base.Configure(builder);

            builder.ToTable("master_inspection_item", "public");

            builder.Property(x => x.Name).HasColumnName("name");
            builder.Property(x => x.Description).HasColumnName("description");
            builder.Property(x => x.SortNo).HasColumnName("sort_no");
            builder.Property(x => x.RptSortNo).HasColumnName("rpt_sort_no");
            builder.Property(x => x.DamageAreaId).HasColumnName("damage_area_id");
            builder.HasOne(x => x.DamageArea)
                .WithMany()
                .HasForeignKey(x => x.DamageAreaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
