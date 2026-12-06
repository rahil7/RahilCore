using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.MasterData;
using RahilCore.Infrastructure.Persistence.Configurations.Common;

namespace RahilCore.Infrastructure.Persistence.Configurations.MasterData
{
    public sealed class MasterTierConfiguration : BaseMasterEntityConfiguration<MasterTierEn>
    {
        public override void Configure(EntityTypeBuilder<MasterTierEn> builder)
        {
            base.Configure(builder);

            builder.ToTable("master_tiers", "public");

            builder.Property(x => x.Name).HasColumnName("name");
        }
    }
}
