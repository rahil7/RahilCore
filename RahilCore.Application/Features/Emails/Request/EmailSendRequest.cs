namespace RahilCore.Application.Features.Emails.Request
{
    public sealed class EmailSendRequest
    {
        public string To { get; set; } = null!;

        public List<string> Cc { get; set; } = [];
        public List<string> Bcc { get; set; } = [];

        public string Subject { get; set; } = null!;
        public string Body { get; set; } = null!;
    }
}
