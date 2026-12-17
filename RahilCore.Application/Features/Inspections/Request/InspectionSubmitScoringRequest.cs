using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Inspections.Request
{
    public sealed class InspectionSubmitScoringRequest
    {
        [Required]
        public string Grade { get; set; } = string.Empty;

        [Required]
        public string InteriorGrade { get; set; } = string.Empty;

        [Required]
        public string ExteriorGrade { get; set; } = string.Empty;

        [Required]
        public string EngineGrade { get; set; } = string.Empty;

        [Required]
        public string ReportNote { get; set; } = string.Empty;

        [Required]
        public bool IsMajorAccidentFree { get; set; } = true;

        [Required]
        public bool IsFloodFree { get; set; } = true;

        [Required]
        public string Note { get; set; } = string.Empty;
    }
}
