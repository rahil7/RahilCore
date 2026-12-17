namespace RahilCore.Application.Abstractions.Persistence
{
    public interface IHtmlPdfRenderer
    {
        Task<byte[]> RenderAsync(string html, CancellationToken ct = default);
    }
}
