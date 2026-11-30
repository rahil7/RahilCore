using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.MasterData;
using RahilCore.Infrastructure.Persistence.Configurations.Common;

namespace RahilCore.Infrastructure.Persistence.Configurations.MasterData
{
    public sealed class MasterInspectionDamageNoteConfiguration : BaseMasterEntityConfiguration<MasterInspectionDamageNoteEn>
    {
        public override void Configure(EntityTypeBuilder<MasterInspectionDamageNoteEn> builder)
        {
            base.Configure(builder);

            builder.ToTable("master_inspection_damage_note", "public");

            builder.Property(x => x.Name).HasColumnName("name");
            builder.Property(x => x.SizeCode).HasColumnName("size_code");
            builder.Property(x => x.Description).HasColumnName("description");
        }
    }
}
