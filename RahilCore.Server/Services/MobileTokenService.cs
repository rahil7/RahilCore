using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RahilCore.Server.Contracts.Mobile;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RahilCore.Server.Services
{
    public class MobileTokenService(IOptions<MobileJwtOptions> options)
    {
        private readonly MobileJwtOptions _options = options.Value;

        public (string token, DateTime expiresAt) Generate(Guid userId,string username,string displayName,string userLevelCode)
        {
            var now = DateTime.UtcNow;
            var expiresAt = now.AddDays(_options.ExpiryInDays);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("username", username),
                new(ClaimTypes.Name, displayName),
                new("userlevel", userLevelCode)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_options.SecretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: credentials);

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);

            return (token, expiresAt);
        }
    }
}
