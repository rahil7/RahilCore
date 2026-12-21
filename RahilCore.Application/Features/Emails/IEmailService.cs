using RahilCore.Application.Features.Emails.DTOs;
using RahilCore.Application.Features.Emails.Request;

namespace RahilCore.Application.Features.Emails
{
    public interface IEmailService
    {
        Task<EmailSendResult> SendAsync(EmailSendRequest request,CancellationToken ct = default);
    }
}
