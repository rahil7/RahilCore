using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.Inspections;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionEmailLogConfiguration : IEntityTypeConfiguration<InspectionEmailLogEn>
    {
        public void Configure(EntityTypeBuilder<InspectionEmailLogEn> builder)
        {
            builder.ToTable("inspection_email_logs", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.InspectionId)
                .HasColumnName("inspection_id");

            builder.Property(x => x.RecipientEmail)
                .HasColumnName("recipient_email")
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.CcEmails)
                .HasColumnName("cc_emails")
                .HasColumnType("jsonb");

            builder.Property(x => x.BccEmails)
                .HasColumnName("bcc_emails")
                .HasColumnType("jsonb");

            builder.Property(x => x.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValue("READY");

            builder.Property(x => x.AttemptCount)
                .HasColumnName("attempt_count")
                .HasDefaultValue(0);

            builder.Property(x => x.SentCount).HasColumnName("sent_count");

            builder.Property(x => x.MaxAttempts)
                .HasColumnName("max_attempts")
                .HasDefaultValue(3);

            builder.Property(x => x.CycleNo)
                .HasColumnName("cycle_no")
                .HasDefaultValue(1);

            builder.Property(x => x.LastAttemptAt)
                .HasColumnName("last_attempt_at");

            builder.Property(x => x.SentAt).HasColumnName("sent_at");
            builder.Property(x => x.SentBy).HasColumnName("sent_by");

            builder.Property(x => x.LastError)
                .HasColumnName("last_error");

            builder.Property(x => x.ResetAt)
                .HasColumnName("reset_at");

            builder.Property(x => x.ResetBy)
                .HasColumnName("reset_by")
                .HasMaxLength(100);

            builder.Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            builder.Property(x => x.UpdatedAt)
                .HasColumnName("updated_at");

            builder.HasIndex(x => x.InspectionId)
                .IsUnique();
        }
    }
}
