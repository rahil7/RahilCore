using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Features.Mobile.Inspections;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Request;
using RahilCore.Application.Features.Mobile.Inspections.Response;
using RahilCore.Server.Contracts.Common;
using System.Security.Claims;

namespace RahilCore.Server.Controllers.Mobile
{
    [ApiController]
    [Route("api/mobile/inspections")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class MobileInspectionsController(IMobileInspectionService inspectionService, ILogger<MobileInspectionsController> logger) : ControllerBase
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

        [HttpPost("{id:long}/submit/{assignmentId:long}")]
        public async Task<ActionResult<ApiResponse<SubmitInspectionResponse>>> Submit([FromRoute] long id, [FromRoute] long assignmentId, [FromBody] InspectionSubmitRequest request, CancellationToken ct)
        {
            var userLevel = User.FindFirstValue("userlevel");
            var username = User.FindFirstValue("username");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel) || username is null)
            {
                return Forbid();
            }

            var result = await inspectionService.Submit(id, assignmentId, request, username, ct);

            return Ok(
                new ApiResponse<SubmitInspectionResponse>(
                    Success: true,
                    Message: "Inspection submitted successfully.",
                    Data: result));
        }

        [HttpPost("{id:long}/files/upload-batch/{assignmentId:long}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse<UploadInspectionFilesResponse>>> UploadFiles([FromRoute] long id, [FromRoute] long assignmentId, [FromForm] UploadInspectionFilesRequest request,CancellationToken ct)
        {
            logger.LogWarning("[UPLOAD CONTROLLER CHECK] Endpoint reached. InspectionId: {InspectionId}, AssignmentId: {AssignmentId}",id,assignmentId);

            var userLevel = User.FindFirstValue("userlevel");
            var username = User.FindFirstValue("username");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel) || username is null)
                return Forbid();

            var result = await inspectionService.UploadFiles(id, assignmentId,request,username,ct);

            return Ok(
                new ApiResponse<UploadInspectionFilesResponse>(
                    Success: true,
                    Message: "Inspection files uploaded.",
                    Data: result));
        }

    }
}
