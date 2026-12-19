using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Inspections.Request
{
    public sealed class InspectionItemUpdateRequest
    {
        [Required]
        public string Value { get; set; } = string.Empty;
        public string? Note { get; set; }
    }
}
