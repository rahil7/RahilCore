namespace RahilCore.Server.Contracts.Mobile
{
    public sealed class MobileLoginResponse
    {
        public string AccessToken { get; set; } = null!;
        public string TokenType { get; set; } = "Bearer";
        public DateTime ExpiresAt { get; set; }

        public Guid UserId { get; set; }
        public string Username { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string UserLevel { get; set; } = null!;
    }
}
