using Microsoft.Playwright;
using RahilCore.Application.Abstractions.Persistence;

namespace RahilCore.Infrastructure.Reports.Inspection
{
    public sealed class PlaywrightPdfRenderer : IHtmlPdfRenderer, IAsyncDisposable
    {
        private IPlaywright? playwright;

        private readonly Lazy<Task<IBrowser>> browser;

        public PlaywrightPdfRenderer()
        {
            browser = new Lazy<Task<IBrowser>>(InitializeBrowserAsync);
        }

        private async Task<IBrowser> InitializeBrowserAsync()
        {
            playwright = await Playwright.CreateAsync();

            return await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = true
                });
        }

        public async Task<byte[]> RenderAsync(string html,string? imageDirectory = null,CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var browserInstance = await browser.Value;

            await using var page = await browserInstance.NewPageAsync();

            if (!string.IsNullOrWhiteSpace(imageDirectory))
            {
                var fullDirectory = Path.GetFullPath(imageDirectory);

                await page.RouteAsync("https://report.local/report-images/**", async route =>
                {
                    var requestPath = new Uri(route.Request.Url).AbsolutePath;
                    var fileName = Path.GetFileName(requestPath);
                    var filePath = Path.Combine(fullDirectory, fileName);

                    if (!File.Exists(filePath))
                    {
                        await route.AbortAsync();
                        return;
                    }

                    await route.FulfillAsync(new RouteFulfillOptions
                    {
                        Path = filePath,
                        ContentType = "image/jpeg"
                    });
                });
            }

            await page.SetContentAsync(
                html,
                new PageSetContentOptions
                {
                    WaitUntil = WaitUntilState.NetworkIdle
                });

            await page.EvaluateAsync("""
                async () => {
                    await document.fonts.ready;

                    await Promise.all(
                        Array.from(document.images).map(img => {
                            if (img.complete)
                                return Promise.resolve();

                            return new Promise(resolve => {
                                img.onload = resolve;
                                img.onerror = resolve;
                            });
                        })
                    );

                    const failedImages = Array.from(document.images)
                        .filter(img => !img.naturalWidth);

                    if (failedImages.length > 0) {
                        console.error(
                            "Failed images:",
                            failedImages.map(img => img.src)
                        );
                    }
                }
                """);

            ct.ThrowIfCancellationRequested();

            return await page.PdfAsync(new PagePdfOptions
            {
                Format = "A4",
                PrintBackground = true,
                PreferCSSPageSize = true,
                DisplayHeaderFooter = true,
                HeaderTemplate = "<div></div>",
                FooterTemplate = """
                    <div style="
                        width: 100%;
                        text-align: center;
                        font-family: Arial, sans-serif;
                        font-size: 9px;
                        color: #888;">
                        Page <span class="pageNumber"></span>
                        of <span class="totalPages"></span>
                    </div>
                    """
            });
        }

        public async ValueTask DisposeAsync()
        {
            if (!browser.IsValueCreated)
                return;

            try
            {
                var browserInstance = await browser.Value;
                await browserInstance.CloseAsync();
            }
            finally
            {
                playwright?.Dispose();
            }
        }
    }
}
