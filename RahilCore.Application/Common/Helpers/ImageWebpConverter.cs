
using SkiaSharp;

namespace RahilCore.Application.Common.Helpers
{
    public static class ImageWebpConverter
    {
        private const int Quality = 82;

        public static Task<MemoryStream> ConvertAsync(
            Stream source,
            CancellationToken ct = default)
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


    }
}
