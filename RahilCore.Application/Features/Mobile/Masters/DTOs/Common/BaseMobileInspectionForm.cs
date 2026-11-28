namespace RahilCore.Application.Features.Mobile.Masters.DTOs.Common
{
    public abstract class BaseMobileInspectionForm
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int SortNo { get; set; }
    }
}
