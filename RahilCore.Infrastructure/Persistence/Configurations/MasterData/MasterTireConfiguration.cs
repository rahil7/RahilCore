using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.MasterData;
using RahilCore.Infrastructure.Persistence.Configurations.Common;

namespace RahilCore.Infrastructure.Persistence.Configurations.MasterData
{
    public sealed class MasterTireConfiguration : BaseMasterEntityConfiguration<MasterTireEn>
    {
        public override void Configure(EntityTypeBuilder<MasterTireEn> builder)
        {
            base.Configure(builder);

            builder.ToTable("master_tiers", "public");

            builder.Property(x => x.Name).HasColumnName("name");
        }
    }
}
