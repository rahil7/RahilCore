namespace RahilCore.Application.Abstractions.Persistence
{
    public interface IHtmlPdfRenderer
    {
        Task<byte[]> RenderAsync(
            string html,
            string? imageDirectory = null,
            bool showPageNumbers = true,
            CancellationToken ct = default);
    }
}
