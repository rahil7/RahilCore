namespace RahilCore.Application.Features.Emails.DTOs
{
    public sealed class EmailAttachmentDto
    {
        public string FileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public Stream Content { get; set; } = null!;
    }
}
