using RahilCore.Application.Features.Emails;
using RahilCore.Application.Features.Emails.DTOs;
using Scriban;

namespace RahilCore.Infrastructure.Email
{
    public sealed class EmailTemplateService : IEmailTemplateService
    {
        private readonly string _templatePath;

        public EmailTemplateService()
        {
            _templatePath = Path.Combine(
                AppContext.BaseDirectory,
                "Email",
                "Templates",
                "inspection-report.html");
        }

        public async Task<string> RenderInspectionReportAsync(InspectionReportEmailDto model,CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(model);

            if (!File.Exists(_templatePath))
                throw new FileNotFoundException(
                    "Email template tidak ditemukan.",
                    _templatePath);

            var html = await File.ReadAllTextAsync(_templatePath, ct);

            var template = Template.Parse(html);

            if (template.HasErrors)
            {
                var errors = string.Join(
                    Environment.NewLine,
                    template.Messages);

                throw new InvalidOperationException(
                    $"Email template tidak valid: {errors}");
            }

            var templateModel = new
            {
                customer_name = model.CustomerName,
                vehicle_name = model.VehicleName,
                plate_no = model.PlateNo,
                report_url = model.ReportUrl,
                certificate_url = model.CertificateUrl
            };

            return template.Render(templateModel);
        }
    }
}
