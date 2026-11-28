using System.ComponentModel.DataAnnotations;

namespace RahilCore.Server.Contracts.Mobile
{
    public sealed class MobileLoginRequest
    {
        [Required]
        public string Username { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }
}
