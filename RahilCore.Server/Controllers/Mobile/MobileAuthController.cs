using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Features.Auth;
using RahilCore.Server.Contracts.Common;
using RahilCore.Server.Contracts.Mobile;
using RahilCore.Server.Services;
using System.Security.Claims;

namespace RahilCore.Server.Controllers.Mobile;

[ApiController]
[Route("api/mobile/auth")]
public sealed class MobileAuthController(
    AuthService authService,
    MobileTokenService mobileTokenService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<MobileLoginResponse>>> Login([FromBody] MobileLoginRequest request,CancellationToken ct)
    {
        var result = await authService.LoginAsync(
            request.Username,
            request.Password,
            ct);

        if (result is null || !UserLevelCode.ALLOWED_MOBILE.Contains(result.UserLevelCode))
        {
            return Unauthorized(new ApiResponse<MobileLoginResponse>(false,"User not found",null));
        }

        var (token, expiresAt) = mobileTokenService.Generate(
            result.UserId,
            result.Username,
            result.DisplayName,
            result.UserLevelCode);

        var response = new MobileLoginResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresAt = expiresAt,
            UserId = result.UserId,
            Username = result.Username,
            DisplayName = result.DisplayName,
            UserLevel = result.UserLevelCode
        };

        return Ok(
            new ApiResponse<MobileLoginResponse>(
                true,
                "Login berhasil.",
                response));
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("me")]
    public ActionResult<ApiResponse<MobileMeResponse>> Me()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue("sub");

        var username = User.FindFirstValue("username");
        var displayName = User.FindFirstValue(ClaimTypes.Name);
        var userLevel = User.FindFirstValue("userlevel");

        if (!Guid.TryParse(userIdValue, out var userId)
            || username is null
            || displayName is null
            || userLevel is null)
        {
            return Unauthorized(
                new ApiResponse<MobileMeResponse>(
                    false,
                    "Token tidak valid.",
                    null));
        }

        var response = new MobileMeResponse
        {
            UserId = userId,
            Username = username,
            DisplayName = displayName,
            UserLevel = userLevel
        };

        return Ok(
            new ApiResponse<MobileMeResponse>(
                true,
                "Data user berhasil diambil.",
                response));
    }

}