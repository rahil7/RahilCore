using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Features.Mobile.Inspections;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Request;
using RahilCore.Server.Contracts.Common;
using System.Security.Claims;

namespace RahilCore.Server.Controllers.Mobile
{
    [ApiController]
    [Route("api/mobile/inspections")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class MobileInspectionsController(IMobileInspectionService inspectionService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<MobileInspectionListDto>>>> Inspections(CancellationToken ct)
        {
            var userLevel = User.FindFirstValue("userlevel");
            var username = User.FindFirstValue("username");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel) || username is null)
            {
                return Forbid();
            }

            var data = await inspectionService.GetInspections(username,ct);

            return Ok(
                new ApiResponse<IReadOnlyList<MobileInspectionListDto>>(
                    Success: true,
                    Message: "Success",
                    Data: data));
        }

        [HttpPost("submit")]
        public async Task<ActionResult<ApiResponse<long>>> Submit([FromBody] InspectionSubmitRequest request, CancellationToken ct)
        {
            var userLevel = User.FindFirstValue("userlevel");
            var username = User.FindFirstValue("username");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel) || username is null)
            {
                return Forbid();
            }

            var id = await inspectionService.Submit(request, username, ct);

            return Ok(
                new ApiResponse<long>(
                    Success: true,
                    Message: "Inspection submitted successfully.",
                    Data: id));
        }

    }
}
