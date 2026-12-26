namespace RahilCore.Application.Features.Customers
{
    public sealed class InspectionRevisionHistoryEn
    {
        public long Id { get; set; }
        public long InspectionId { get; set; }
        public int RevNo { get; set; }
        public string PrevInspNo { get; set; } = null!;
        public string NewInspNo { get; set; } = null!;
        public string? Note { get; set; }
        public string? Snapshot { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = null!;
    }
}
