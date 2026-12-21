using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.Inspections;

namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionEmailAttemptConfiguration : IEntityTypeConfiguration<InspectionEmailAttemptEn>
    {
        public void Configure(EntityTypeBuilder<InspectionEmailAttemptEn> builder)
        {
            builder.ToTable("inspection_email_attempts", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.EmailLogId)
                .HasColumnName("email_log_id");

            builder.Property(x => x.CycleNo)
                .HasColumnName("cycle_no");

            builder.Property(x => x.AttemptNo)
                .HasColumnName("attempt_no");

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
                .HasDefaultValue("SENDING");

            builder.Property(x => x.ErrorMessage)
                .HasColumnName("error_message")
                .HasColumnType("text");

            builder.Property(x => x.ProviderMessageId)
                .HasColumnName("provider_message_id")
                .HasMaxLength(255);

            builder.Property(x => x.AttemptedAt)
                .HasColumnName("attempted_at");

            builder.Property(x => x.CompletedAt)
                .HasColumnName("completed_at");

            builder.HasOne(x => x.EmailLog)
                .WithMany()
                .HasForeignKey(x => x.EmailLogId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new
            {
                x.EmailLogId,
                x.CycleNo,
                x.AttemptNo
            }).IsUnique();
        }
    }
}
