using RahilCore.Domain.Entities.Common;
using RahilCore.Domain.Entities.Orders;

namespace RahilCore.Domain.Entities.Inspections
{
    public sealed class InspectionEn : BaseMasterEntity
    {
        public long OrderItemId { get; set; }
        public InspectionOrderItemEn? OrderItem { get; set; }

        public string InspectionNo { get; set; } = null!;
        public long StatusId { get; set; }
        public MasterParameterEn? Status { get; set; }

        public DateTimeOffset? StartedAt { get; set; }   // Waktu inspector mulai inspeksi (klik Start)
        public DateTimeOffset? SubmittedAt { get; set; } // Waktu inspector submit inspeksi (klik Submit)
        public DateTime? ReceivedAt { get; set; }   // Waktu server menerima data
        public string? SubmittedBy { get; set; }
        
        public decimal? CurrentScore { get; set; }
        public string? CurrentGrade { get; set; }
        public string? InteriorGrade { get; set; }
        public string? ExteriorGrade { get; set; }
        public string? EngineGrade { get; set; }

        public DateTime? ScoredAt { get; set; }
        public string? ScoredBy { get; set; }
        public string? ScoredNote { get; set; }

        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApprovalNote { get; set; }

        public bool? IsOptimal { get; set; }
        public bool? IsTestDrive { get; set; }
        public bool? IsRepaint { get; set; }
        public string? InspectionNote { get; set; }
        public Guid? ClientSubmissionId { get; set; }

        public string? FileName { set; get; }
        public string? StorageKey { set; get; }
        public string? FileType { set; get; }
        public long? FileSize { set; get; }

        public bool IsMajorAccidentFree { set; get; }
        public bool IsFloodFree { set; get; }
        public string? RptNote { set; get; }

        public string? RptFileName { set; get; }
        public long? RptFileSize { set; get; }
        public string? RptStorageKeyInt { set; get; }
        public string? RptStorageKeyPub { set; get; }

        public string? CrtFileName { set; get; }
        public long? CrtFileSize { set; get; }
        public string? CrtStorageKeyInt { set; get; }
        public string? CrtStorageKeyPub { set; get; }

        public bool? RptHasGenerate { set; get; }
        public DateTime? RptGeneratedAt { set; get; }
        public string? RptGeneratedBy { set; get; }
        public bool? HaveSertificate { set; get; }
        public bool? CanRevision { set; get; }
    }
}
