using Microsoft.AspNetCore.Http;

namespace RahilCore.Application.Features.Mobile.Inspections.Request
{
    public sealed class UploadInspectionFilesRequest
    {
        public List<UploadInspectionFileItemRequest> Files { get; set; } = [];
    }

    public sealed class UploadInspectionFileItemRequest
    {
        public long ServerFileId { get; set; }

        public IFormFile? File { get; set; }
    }
}
