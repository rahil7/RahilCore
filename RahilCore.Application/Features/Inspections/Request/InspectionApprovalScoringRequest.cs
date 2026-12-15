using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Inspections.Request
{
    public sealed class InspectionApprovalScoringRequest
    {
        [Required]
        public string Note { get; set; } = string.Empty;
    }
}
