namespace RahilCore.Server.Contracts.Mobile
{
    public sealed class MobileMeResponse
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string UserLevel { get; set; } = null!;
    }
}
