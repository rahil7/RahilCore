using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RahilCore.Application.Features.Inspections.Request
{
    public sealed class DamageAddRequest
    {
        [Required]
        public long DamageAreaId { get; set; }

        [Required]
        public long FormItemId { get; set; }

        [Required]
        public long DamageNoteId { get; set; }

        [Required]
        public string? Note { get; set; }

        [Required]
        public IFormFile? File { get; set; }
    }
}
