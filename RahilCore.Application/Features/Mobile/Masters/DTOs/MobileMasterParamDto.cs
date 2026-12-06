namespace RahilCore.Application.Features.Mobile.Inspections.DTOs
{
    public sealed class MobileMasterParamDto
    {
        public long Id { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Value { get; set; }
        public string? Description { get; set; }
    }
}
