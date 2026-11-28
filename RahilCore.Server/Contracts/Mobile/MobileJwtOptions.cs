namespace RahilCore.Server.Contracts.Mobile
{
    public sealed class MobileJwtOptions
    {
        public const string SectionName = "MobileJwt";
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public string SecretKey { get; set; } = null!;
        public int ExpiryInDays { get; set; } = 7;
    }
}
