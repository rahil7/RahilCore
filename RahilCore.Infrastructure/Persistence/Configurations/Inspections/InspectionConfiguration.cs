using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.Common;
namespace RahilCore.Infrastructure.Persistence.Configurations.Inspections
{
    public sealed class InspectionConfiguration : BaseMasterEntityConfiguration<InspectionEn>
    {
        public override void Configure(EntityTypeBuilder<InspectionEn> builder)
        {
            base.Configure(builder);
            builder.ToTable("inspections", "public");

            builder.Property(x => x.OrderItemId).HasColumnName("order_item_id");
            builder.HasOne(x => x.OrderItem)
                .WithMany()
                .HasForeignKey(x => x.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.InspectionNo).HasColumnName("inspection_no");

            builder.Property(x => x.StatusId).HasColumnName("status_id");
            builder.HasOne(x => x.Status)
                .WithMany()
                .HasForeignKey(x => x.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.StartedAt).HasColumnName("started_at");

            builder.Property(x => x.ReceivedAt).HasColumnName("received_at");

            builder.Property(x => x.SubmittedAt).HasColumnName("submitted_at");

            builder.Property(x => x.SubmittedBy).HasColumnName("submitted_by");

            builder.Property(x => x.CurrentScore).HasColumnName("current_score");
            builder.Property(x => x.CurrentGrade).HasColumnName("current_grade");
            builder.Property(x => x.InteriorGrade).HasColumnName("interior_grade");
            builder.Property(x => x.ExteriorGrade).HasColumnName("exterior_grade");
            builder.Property(x => x.EngineGrade).HasColumnName("engine_grade");

            builder.Property(x => x.ScoredAt).HasColumnName("scored_at");
            builder.Property(x => x.ScoredBy).HasColumnName("scored_by");
            builder.Property(x => x.ScoredNote).HasColumnName("scored_note");

            builder.Property(x => x.ApprovedAt).HasColumnName("approved_at");
            builder.Property(x => x.ApprovedBy).HasColumnName("approved_by");
            builder.Property(x => x.ApprovalNote).HasColumnName("approval_note");

            builder.Property(x => x.IsOptimal).HasColumnName("is_optimal");
            builder.Property(x => x.IsTestDrive).HasColumnName("is_test_drive");
            builder.Property(x => x.IsRepaint).HasColumnName("is_repaint");
            builder.Property(x => x.InspectionNote).HasColumnName("inspection_note");
            builder.Property(x => x.ClientSubmissionId).HasColumnName("client_submission_id").HasColumnType("uuid");

            builder.Property(x => x.FileName).HasColumnName("file_name");
            builder.Property(x => x.StorageKey).HasColumnName("storage_key");
            builder.Property(x => x.FileType).HasColumnName("file_type");
            builder.Property(x => x.FileSize).HasColumnName("file_size");

            builder.Property(x => x.IsMajorAccidentFree).HasColumnName("is_major_accident_free").HasDefaultValue(true);
            builder.Property(x => x.IsFloodFree).HasColumnName("is_flood_free").HasDefaultValue(true);

            builder.Property(x => x.RptFileName).HasColumnName("rpt_file_name");
            builder.Property(x => x.RptFileSize).HasColumnName("rpt_file_size");
            builder.Property(x => x.RptStorageKeyInt).HasColumnName("rpt_storage_key_int");
            builder.Property(x => x.RptStorageKeyPub).HasColumnName("rpt_storage_key_pub");

            builder.Property(x => x.CrtFileName).HasColumnName("crt_file_name");
            builder.Property(x => x.CrtFileSize).HasColumnName("crt_file_size");
            builder.Property(x => x.CrtStorageKeyInt).HasColumnName("crt_storage_key_int");
            builder.Property(x => x.CrtStorageKeyPub).HasColumnName("crt_storage_key_pub");

            builder.Property(x => x.RptNote).HasColumnName("rpt_note");

            builder.Property(x => x.RptHasGenerate).HasColumnName("rpt_has_generate").HasDefaultValue(false);
            builder.Property(x => x.RptGeneratedAt).HasColumnName("rpt_generated_at");
            builder.Property(x => x.RptGeneratedBy).HasColumnName("rpt_generated_by");
            builder.Property(x => x.HaveSertificate).HasColumnName("have_sertificate");
            builder.Property(x => x.CanRevision).HasColumnName("can_revision").HasDefaultValue(false);
        }
    }
}
