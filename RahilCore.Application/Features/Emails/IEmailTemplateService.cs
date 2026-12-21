using RahilCore.Application.Features.Emails.DTOs;

namespace RahilCore.Application.Features.Emails
{
    public interface IEmailTemplateService
    {
        Task<string> RenderInspectionReportAsync(InspectionReportEmailDto model,CancellationToken ct = default);
    }
}
