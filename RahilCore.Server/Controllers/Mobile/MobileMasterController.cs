using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections;
using RahilCore.Application.Features.Mobile.Inspections.DTOs;
using RahilCore.Application.Features.Mobile.Inspections.Response;
using RahilCore.Application.Features.Mobile.Masters.DTOs;
using RahilCore.Server.Contracts.Common;
using System.Security.Claims;

namespace RahilCore.Server.Controllers.Mobile
{
    [ApiController]
    [Route("api/mobile/masters")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class MobileMasterController(IMobileMasterService masterService) : ControllerBase
    {
        
        [HttpGet("params")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<MobileMasterParamDto>>>> Parameters(CancellationToken ct)
        {
            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel))
            {
                return Forbid();
            }

            var data = await masterService.GetMasterParams(ct);

            if (data.Count <= 0)
            {
                return NotFound(
                    new ApiResponse<IReadOnlyList<MobileMasterParamDto>>(
                        Success: false,
                        Message: "Master parameters not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<IReadOnlyList<MobileMasterParamDto>>(
                    Success: true,
                    Message: "Success",
                    Data: data));
        }

        [HttpGet("tiers")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<MobileMasterTierDto>>>> Tiers(CancellationToken ct)
        {
            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel))
            {
                return Forbid();
            }

            var data = await masterService.GetMasterTiers(ct);

            if (data.Count <= 0)
            {
                return NotFound(
                    new ApiResponse<IReadOnlyList<MobileMasterTierDto>>(
                        Success: false,
                        Message: "Master tiers not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<IReadOnlyList<MobileMasterTierDto>>(
                    Success: true,
                    Message: "Success",
                    Data: data));
        }

        [HttpGet("vehicles")]
        public async Task<ActionResult<ApiResponse<MobileVehicleMasterResponse>>> Vehicles(CancellationToken ct)
        {
            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel))
            {
                return Forbid();
            }

            var data = await masterService.GetVehicles(ct);

            if (data is null)
            {
                return NotFound(
                    new ApiResponse<MobileVehicleMasterResponse>(
                        Success: false,
                        Message: "Vehicles not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<MobileVehicleMasterResponse>(
                    Success: true,
                    Message: "Success",
                    Data: data));
        }

        [HttpGet("customers")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<MobileCustomerDto>>>> Customers(CancellationToken ct)
        {
            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel))
            {
                return Forbid();
            }

            var data = await masterService.GetCustomers(ct);

            if (data is null)
            {
                return NotFound(
                    new ApiResponse<IReadOnlyList<MobileCustomerDto>>(
                        Success: false,
                        Message: "Customers not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<IReadOnlyList<MobileCustomerDto>>(
                    Success: true,
                    Message: "Success",
                    Data: data));
        }

        [HttpGet("inspection-form")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<MobileFormDto>>>> InspectionForm(CancellationToken ct)
        {
            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel))
            {
                return Forbid();
            }

            var data = await masterService.InspectionForm(ct);

            if (data.Count <= 0)
            {
                return NotFound(
                    new ApiResponse<IReadOnlyList<MobileFormDto>>(
                        Success: false,
                        Message: "Form not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<IReadOnlyList<MobileFormDto>>(
                    Success: true,
                    Message: "Success",
                    Data: data));
        }

        [HttpGet("damage-notes")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<MobileDamageNoteDto>>>> DamageNotes(CancellationToken ct)
        {
            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_MOBILE.Contains(userLevel))
            {
                return Forbid();
            }

            var data = await masterService.GetDamageNotes(ct);

            if (data is null)
            {
                return NotFound(
                    new ApiResponse<IReadOnlyList<MobileDamageNoteDto>>(
                        Success: false,
                        Message: "Notes not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<IReadOnlyList<MobileDamageNoteDto>>(
                    Success: true,
                    Message: "Success",
                    Data: data));
        }
    }
}
