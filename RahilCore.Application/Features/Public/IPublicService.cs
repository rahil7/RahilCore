namespace RahilCore.Application.Features.Public
{
    public interface IPublicService
    {
        Task<string> GetCertificateUrl(string token, CancellationToken ct = default);
        Task<string> GetReportUrl(string token, CancellationToken ct = default);
    }
}
