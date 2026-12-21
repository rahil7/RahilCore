namespace RahilCore.Application.Features.Emails.DTOs
{
    public sealed class InspectionReportEmailDto
    {
        public string CustomerName { get; set; } = null!;
        public string VehicleName { get; set; } = null!;
        public string PlateNo { get; set; } = null!;

        public string ReportUrl { get; set; } = null!;
        public string? CertificateUrl { get; set; }
    }
}
