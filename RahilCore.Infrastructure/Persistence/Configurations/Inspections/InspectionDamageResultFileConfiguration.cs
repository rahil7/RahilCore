using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.Common;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionDamageResultFileConfiguration : BaseMasterEntityConfiguration<InspectionDamageResultFileEn>
    {
        public override void Configure(EntityTypeBuilder<InspectionDamageResultFileEn> builder)
        {
            base.Configure(builder);

            builder.ToTable("inspection_damage_result_files", "public");

            builder.Property(x => x.ResultId).HasColumnName("result_id");
            builder.Property(x => x.LocalFileId).HasColumnName("local_file_id").HasColumnType("uuid");
            builder.Property(x => x.FileName).HasColumnName("file_name");
            builder.Property(x => x.ObjectKey).HasColumnName("object_key");
            builder.Property(x => x.ContentType).HasColumnName("content_type");
            builder.Property(x => x.FileSize).HasColumnName("file_size");
            builder.Property(x => x.SortNo).HasColumnName("sort_no");
            builder.Property(x => x.UploadedAt).HasColumnName("uploaded_at");
        }
    }
}
