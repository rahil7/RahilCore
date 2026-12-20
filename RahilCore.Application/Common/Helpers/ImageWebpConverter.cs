
using SkiaSharp;

namespace RahilCore.Application.Common.Helpers
{
    public static class ImageWebpConverter
    {
        private const int Quality = 75;

        public static Task<MemoryStream> ConvertAsync(Stream source,CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(source);

            if (!source.CanRead)
                throw new ArgumentException("Source stream must be readable.", nameof(source));

            ct.ThrowIfCancellationRequested();

            using var bitmap = SKBitmap.Decode(source);

            if (bitmap is null)
                throw new InvalidDataException("File gambar tidak dapat dibaca.");

            using var image = SKImage.FromBitmap(bitmap);
            using var encoded = image.Encode(SKEncodedImageFormat.Webp, Quality);

            if (encoded is null)
                throw new InvalidOperationException("Gagal mengonversi gambar ke format WebP.");

            var output = new MemoryStream();

            try
            {
                encoded.SaveTo(output);
                ct.ThrowIfCancellationRequested();
                output.Position = 0;

                return Task.FromResult(output);
            }
            catch
            {
                output.Dispose();
                throw;
            }
        }

        public static byte[] ConvertForPdf(Stream source,int maxDimension = 900, int quality = 45)
        {
            using var bitmap = SKBitmap.Decode(source)
                ?? throw new InvalidOperationException("Invalid image.");

            var scale = Math.Min(
                1.0,
                (double)maxDimension /
                Math.Max(bitmap.Width, bitmap.Height));

            var width = Math.Max(1, (int)Math.Round(bitmap.Width * scale));
            var height = Math.Max(1, (int)Math.Round(bitmap.Height * scale));

            using var resized = bitmap.Resize(
                new SKImageInfo(
                    width,
                    height,
                    SKColorType.Rgb888x,
                    SKAlphaType.Opaque),
                new SKSamplingOptions(
                    SKFilterMode.Linear,
                    SKMipmapMode.None))
                ?? throw new InvalidOperationException("Image resize failed.");

            using var image = SKImage.FromBitmap(resized);

            using var encoded = image.Encode(
                SKEncodedImageFormat.Jpeg,
                quality);

            if (encoded is null || encoded.Size == 0)
                throw new InvalidOperationException("Image encoding failed.");

            return encoded.ToArray();
        }

        public static Task<MemoryStream> ConvertForStorageAsync(Stream source, int maxDimension = 1200, int quality = 75, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(source);

            if (!source.CanRead)
                throw new ArgumentException(
                    "Source stream must be readable.",
                    nameof(source));

            ct.ThrowIfCancellationRequested();

            using var bitmap = SKBitmap.Decode(source)
                ?? throw new InvalidDataException("File gambar tidak dapat dibaca.");

            var scale = Math.Min(
                1.0,
                (double)maxDimension / Math.Max(bitmap.Width, bitmap.Height));

            var width = Math.Max(1, (int)Math.Round(bitmap.Width * scale));
            var height = Math.Max(1, (int)Math.Round(bitmap.Height * scale));

            using var resized = bitmap.Resize(
                new SKImageInfo(
                    width,
                    height,
                    SKColorType.Rgb888x,
                    SKAlphaType.Opaque),
                new SKSamplingOptions(
                    SKFilterMode.Linear,
                    SKMipmapMode.None))
                ?? throw new InvalidOperationException("Image resize failed.");

            using var image = SKImage.FromBitmap(resized);

            using var encoded = image.Encode(
                SKEncodedImageFormat.Webp,
                quality)
                ?? throw new InvalidOperationException("Image encoding failed.");

            var output = new MemoryStream();
            encoded.SaveTo(output);
            output.Position = 0;

            return Task.FromResult(output);
        }
    }
}
