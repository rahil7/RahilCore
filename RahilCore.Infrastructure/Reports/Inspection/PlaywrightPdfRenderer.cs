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


        public async Task<byte[]> RenderAsync(
            string html,
            CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var browserInstance = await browser.Value;

            ct.ThrowIfCancellationRequested();

            await using var page = await browserInstance.NewPageAsync();

            await page.SetContentAsync(
                html,
                new PageSetContentOptions
                {
                    WaitUntil = WaitUntilState.NetworkIdle
                });

            await page.EvaluateAsync("""async () => {await document.fonts.ready;}""");

            ct.ThrowIfCancellationRequested();

            return await page.PdfAsync(
                new PagePdfOptions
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
                            color: #888;
                        ">
                            Page <span class="pageNumber"></span>
                            of <span class="totalPages"></span>
                        </div>
                        """,

                    Margin = new Margin
                    {
                        Top = "0",
                        Right = "0",
                        Bottom = "12mm",
                        Left = "0"
                    }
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
