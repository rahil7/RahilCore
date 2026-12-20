using Microsoft.AspNetCore.Http;

namespace RahilCore.Application.Features.Inspections.Request
{
    public sealed class DamageUpdateRequest
    {
        public long? FormItemId { get; set; }

        public long? DamageNoteId { get; set; }

        public string? Note { get; set; }

        public IFormFile? File { get; set; }

        public bool? isActive { get; set; }
    }
}
