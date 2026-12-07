using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.Inspections;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionSubmissionFileConfiguration : IEntityTypeConfiguration<InspectionSubmissionFileEn>
    {
        public void Configure(EntityTypeBuilder<InspectionSubmissionFileEn> builder)
        {
            builder.ToTable("inspection_submission_files", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.InspectionId).HasColumnName("inspection_id");
            builder.Property(x => x.LocalFileId).HasColumnName("local_file_id").HasColumnType("uuid");
            builder.Property(x => x.FileCategory).HasColumnName("file_category");
            builder.Property(x => x.ContentType).HasColumnName("content_type");
            builder.Property(x => x.FileName).HasColumnName("file_name");
            builder.Property(x => x.FileSize).HasColumnName("file_size");
            builder.Property(x => x.ObjectKey).HasColumnName("object_key");
            builder.Property(x => x.UploadStatus).HasColumnName("upload_status");
            builder.Property(x => x.UploadedAt).HasColumnName("uploaded_at");
            builder.Property(x => x.UploadedAt).HasColumnName("created_at");
            builder.Property(x => x.CreatedBy).HasColumnName("created_by");
        }
    }
}
