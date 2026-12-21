using RahilCore.Application.Abstractions.Storage;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Common.Exceptions;
using RahilCore.Application.Features.Inspections;
using System.Security.Cryptography;
using System.Text;

namespace RahilCore.Application.Features.Public
{
    public sealed class PublicService(
        IInspectionRepository inspectionRepo,
        IObjectStorageService objectStorageService
        ) : IPublicService
    {
        public Task<string> GetReportUrl(string token, CancellationToken ct = default)
        {
            return GetDocumentUrl(token, false, ct);
        }

        public Task<string> GetCertificateUrl(string token,CancellationToken ct = default)
        {
            return GetDocumentUrl(token, true, ct);
        }

        private async Task<string> GetDocumentUrl(string token,bool isCertificate,CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length != 64)
                throw new BusinessException(404, "Link dokumen tidak valid.");

            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token)))
                .ToLowerInvariant();

            var access = await inspectionRepo.GetPublicAccessByTokenHash(tokenHash, ct);

            if (access is null ||
                access.Status != PublicAccessStatus.ACTIVE)
            {
                throw new BusinessException(404, "Link dokumen tidak valid atau sudah tidak berlaku.");
            }

            if (access.ExpiresAt.HasValue &&
                access.ExpiresAt.Value <= DateTime.UtcNow)
            {
                throw new BusinessException(404, "Link dokumen sudah kedaluwarsa.");
            }

            var inspection = access.Inspection;

            if (inspection is null ||
                inspection.StatusId != InspectionStatus.APPROVED)
            {
                throw new BusinessException(404, "Dokumen tidak tersedia.");
            }

            var objectKey = isCertificate
                ? inspection.CrtStorageKeyPub
                : inspection.RptStorageKeyPub;

            if (string.IsNullOrWhiteSpace(objectKey))
                throw new BusinessException(404, "Dokumen tidak tersedia.");

            return await objectStorageService.GetPresignedUrlAsync(objectKey);
        }
    }
}
