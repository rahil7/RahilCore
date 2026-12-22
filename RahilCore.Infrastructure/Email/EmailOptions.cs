using MailKit.Security;

namespace RahilCore.Infrastructure.Email
{
    public sealed class EmailOptions
    {
        public const string SectionName = "Email";

        public string Host { get; set; } = null!;
        public int Port { get; set; } = 587;

        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;

        public string FromAddress { get; set; } = null!;
        public string FromName { get; set; } = "FAST Inspection";

        public SecureSocketOptions SecureSocketOptions { get; set; } = SecureSocketOptions.StartTls;

        public bool CheckCertificateRevocation { get; set; } = true;
    }
}
