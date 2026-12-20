using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Inspections.Request
{
    public sealed class InspectionPhotoUpdateRequest
    {
        [Required]
        public IFormFile? File { get; set; }

        public string? Note { get; set; }
    }
}
