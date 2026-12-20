using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RahilCore.Application.Abstractions.Storage;
using RahilCore.Infrastructure.Storage.Configurations;

namespace RahilCore.Infrastructure.Storage
{
    public sealed class ObjectStorageService(
            IAmazonS3 s3Client,
            IOptions<ObjectStorageOptions> options,
            ILogger<ObjectStorageService> logger
        ) : IObjectStorageService
    {
        private readonly ObjectStorageOptions _options = options.Value;

        public Task<string> GetPresignedUrlAsync(string objectKey,int expiryMinutes = 15)
        {
            var request = new GetPreSignedUrlRequest
            {
                BucketName = _options.BucketName,
                Key = objectKey,
                Verb = HttpVerb.GET,
                Expires = DateTime.UtcNow.AddMinutes(expiryMinutes)
            };

            return s3Client.GetPreSignedURLAsync(request);
        }

        public async Task DeleteAsync(string objectKey, CancellationToken ct = default)
        {
            var request = new DeleteObjectRequest
            {
                BucketName = _options.BucketName,
                Key = objectKey
            };

            await s3Client.DeleteObjectAsync(request, ct);
        }

        public async Task UploadAsync(Stream fileStream, string objectKey, string contentType, CancellationToken ct = default)
        {
            var request = new PutObjectRequest
            {
                BucketName = _options.BucketName,
                Key = objectKey,
                InputStream = fileStream,
                ContentType = contentType,
                AutoCloseStream = false
            };

            try
            {
                await s3Client.PutObjectAsync(request, ct);
            }
            catch (AmazonS3Exception ex)
            {
                logger.LogError(ex,
                    """
                        S3 Upload Failed.
                        ErrorCode: {ErrorCode}
                        StatusCode: {StatusCode}
                        Message: {Message}
                        RequestId: {RequestId}
                    """,
                    ex.ErrorCode,
                    ex.StatusCode,
                    ex.Message,
                    ex.RequestId);

                throw;
            }
        }

        public async Task<byte[]> DownloadAsync(string objectKey, CancellationToken ct = default)
        {
            using var response = await s3Client.GetObjectAsync(_options.BucketName, objectKey,ct);

            await using var memory = new MemoryStream();

            await response.ResponseStream.CopyToAsync(memory, ct);

            return memory.ToArray();
        }

        public async Task CopyAsync(string sourceKey, string destinationKey, CancellationToken ct = default)
        {
            var request = new CopyObjectRequest
            {
                SourceBucket = _options.BucketName,
                SourceKey = sourceKey,
                DestinationBucket = _options.BucketName,
                DestinationKey = destinationKey
            };

            await s3Client.CopyObjectAsync(request, ct);
        }

        public async Task<Stream> DownloadStreamAsync(string objectKey, CancellationToken ct = default)
        {
            var response = await s3Client.GetObjectAsync(
                new GetObjectRequest
                {
                    BucketName = _options.BucketName,
                    Key = objectKey
                },
                ct);

            return new S3ResponseStream(response);
        }
    }
}
