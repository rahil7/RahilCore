namespace RahilCore.Application.Features.Inspections.Request
{
    public sealed class InspectionTireRequest
    {
        public List<InspectionTireItemRequest> Items { get; set; } = [];
    }

    public sealed class InspectionTireItemRequest
    {
        public long ResultId { get; set; }

        public InspectionItemUpdateRequest Request { get; set; } = null!;
    }
}
