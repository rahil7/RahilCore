namespace RahilCore.Application.Options
{
    public sealed class AppOptions
    {
        public const string SectionName = "App";

        public string PublicBaseUrl { get; set; } = null!;
    }
}
