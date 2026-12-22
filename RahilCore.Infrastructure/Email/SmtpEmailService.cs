using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Utils;
using RahilCore.Application.Features.Emails;
using RahilCore.Application.Features.Emails.DTOs;
using RahilCore.Application.Features.Emails.Request;

namespace RahilCore.Infrastructure.Email
{
    public sealed class SmtpEmailService (IOptions<EmailOptions> options) : IEmailService
    {
        private readonly EmailOptions _options = options.Value;

        public async Task<EmailSendResult> SendAsync(EmailSendRequest request,CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (string.IsNullOrWhiteSpace(request.To))
                throw new ArgumentException("Email penerima wajib diisi.");

            if (string.IsNullOrWhiteSpace(request.Subject))
                throw new ArgumentException("Subject email wajib diisi.");

            if (string.IsNullOrWhiteSpace(request.Body))
                throw new ArgumentException("Body email wajib diisi.");

            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    _options.FromName,
                    _options.FromAddress));

            message.To.Add(MailboxAddress.Parse(request.To));

            foreach (var email in request.Cc ?? [])
            {
                if (!string.IsNullOrWhiteSpace(email))
                    message.Cc.Add(MailboxAddress.Parse(email));
            }

            foreach (var email in request.Bcc ?? [])
            {
                if (!string.IsNullOrWhiteSpace(email))
                    message.Bcc.Add(MailboxAddress.Parse(email));
            }

            message.Subject = request.Subject;
            message.MessageId = MimeUtils.GenerateMessageId();

            message.Body = new BodyBuilder
            {
                HtmlBody = request.Body
            }.ToMessageBody();

            using var client = new SmtpClient
            {
                CheckCertificateRevocation = _options.CheckCertificateRevocation
            };

            //client.ServerCertificateValidationCallback = (sender, certificate, chain, errors) =>
            //{
            //    Console.WriteLine($"SSL Errors: {errors}");

            //    if (chain is not null)
            //    {
            //        foreach (var status in chain.ChainStatus)
            //        {
            //            Console.WriteLine(
            //                $"Certificate Status: {status.Status} - {status.StatusInformation}");
            //        }
            //    }

            //    return errors == System.Net.Security.SslPolicyErrors.None;
            //};

            await client.ConnectAsync(
                _options.Host,
                _options.Port,
                _options.SecureSocketOptions,
                ct);

            try
            {
                if (!string.IsNullOrWhiteSpace(_options.Username))
                {
                    await client.AuthenticateAsync(
                        _options.Username,
                        _options.Password,
                        ct);
                }

                await client.SendAsync(
                    message,
                    cancellationToken: ct);
            }
            finally
            {
                if (client.IsConnected)
                {
                    try
                    {
                        await client.DisconnectAsync(
                            true,
                            CancellationToken.None);
                    }
                    catch
                    {
                        // Ignore disconnect failure.
                    }
                }
            }

            return new EmailSendResult
            {
                MessageId = message.MessageId
            };
        }

    }
}
