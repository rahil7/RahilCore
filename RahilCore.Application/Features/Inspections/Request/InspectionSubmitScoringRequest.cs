using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Inspections.Request
{
    public sealed class InspectionSubmitScoringRequest
    {
        [Required]
        public string Grade { get; set; } = string.Empty;

        [Required]
        public string Note { get; set; } = string.Empty;
    }
}
