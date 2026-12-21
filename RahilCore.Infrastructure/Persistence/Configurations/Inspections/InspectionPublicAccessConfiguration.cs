using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Application.Common.Constants;
using RahilCore.Domain.Entities.Inspections;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionPublicAccessConfiguration : IEntityTypeConfiguration<InspectionPublicAccessEn>
    {
        public void Configure(EntityTypeBuilder<InspectionPublicAccessEn> builder)
        {
            builder.ToTable("inspection_public_access");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.InspectionId)
                .HasColumnName("inspection_id")
                .IsRequired();

            builder.Property(x => x.TokenHash)
                .HasColumnName("token_hash")
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true)
                .IsRequired();

            builder.Property(x => x.ExpiresAt)
                .HasColumnName("expires_at");

            builder.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            builder.Property(x => x.CreatedBy)
                .HasColumnName("created_by")
                .HasMaxLength(100);

            builder.Property(x => x.RevokedAt)
                .HasColumnName("revoked_at");

            builder.Property(x => x.RevokedBy)
                .HasColumnName("revoked_by")
                .HasMaxLength(100);

            builder.HasOne(x => x.Inspection)
                .WithMany()
                .HasForeignKey(x => x.InspectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.TokenHash)
                .IsUnique()
                .HasDatabaseName("ux_inspection_public_access_token_hash");

            builder.HasIndex(x => x.InspectionId)
                .HasDatabaseName("ix_inspection_public_access_inspection_id");

            builder.Property(x => x.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValue(PublicAccessStatus.PENDING)
                .IsRequired();
        }
    }
}
