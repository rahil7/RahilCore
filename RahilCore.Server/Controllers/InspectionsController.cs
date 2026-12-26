using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RahilCore.Application.Common.Constants;
using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Inspections.Queries;
using RahilCore.Application.Features.Inspections.Reports;
using RahilCore.Application.Features.Inspections.Request;
using RahilCore.Server.Contracts.Common;
using System.Security.Claims;

namespace RahilCore.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InspectionsController(
        IInspectionService inspectionService, 
        IInspectionReportService inspectionReportService
        ) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResponse<InspectionListDto>>> GetPaged([FromQuery] InspectionListQuery query, CancellationToken ct)
        {
            var (items, totalItems) = await inspectionService.GetPagedAsync(query, ct);

            var totalPages = (int)Math.Ceiling(
                totalItems / (double)query.PageSize);

            var response = new PagedResponse<InspectionListDto>(
                Success: true,
                Message: "Inspections retrieved successfully.",
                Data: items,
                Pagination: new PaginationMetadata(
                    Page: query.Page,
                    PageSize: query.PageSize,
                    TotalItems: totalItems,
                    TotalPages: totalPages));

            return Ok(response);
        }

        [HttpGet("filter-options")]
        public async Task<ActionResult<ApiResponse<InspectionFilterOptions>>> GetFilterOptions(CancellationToken ct)
        {
            var options = await inspectionService.GetFilterOptions(ct);

            return Ok(
                new ApiResponse<InspectionFilterOptions>(
                    Success: true,
                    Message: "Inspection filter options retrieved successfully.",
                    Data: options));
        }

        [HttpGet("tire-options")]
        public async Task<ActionResult<ApiResponse<TireOptions>>> GetTireOptions(CancellationToken ct)
        {
            var options = await inspectionService.GetTierOptions(ct);

            return Ok(
                new ApiResponse<TireOptions>(
                    Success: true,
                    Message: "Tier options retrieved successfully.",
                    Data: options));
        }

        [HttpGet("damage-options")]
        public async Task<ActionResult<ApiResponse<DamageOptions>>> GetDamageOptions(CancellationToken ct)
        {
            var options = await inspectionService.GetDamageOptions(ct);

            return Ok(
                new ApiResponse<DamageOptions>(
                    Success: true,
                    Message: "Damage options retrieved successfully.",
                    Data: options));
        }

        [HttpGet("vehicle-options")]
        public async Task<ActionResult<ApiResponse<InspectionVehicleOptions>>> GetVehicleOptions(CancellationToken ct)
        {
            var options = await inspectionService.GetVehicleOptions(ct);

            return Ok(
                new ApiResponse<InspectionVehicleOptions>(
                    Success: true,
                    Message: "Vehicle options retrieved successfully.",
                    Data: options));
        }


        [HttpGet("{id:long}/damage/area/{areaId:long}/items")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<FilterOptionDto>>>> GetDamageAreaItems([FromRoute] long id, [FromRoute] long areaId, CancellationToken ct)
        {
            var options = await inspectionService.GetDamageAreaItems(id,areaId,ct);

            return Ok(
                new ApiResponse<IReadOnlyList<FilterOptionDto>>(
                    Success: true,
                    Message: "Damage items retrieved successfully.",
                    Data: options));
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResponse<InspectionDetailDto>>> GetById([FromRoute] long id, CancellationToken ct)
        {
            var data = await inspectionService.GetDetail(id, ct);

            if (data is null)
            {
                return NotFound(
                    new ApiResponse<InspectionDetailDto>(
                        Success: false,
                        Message: "Inspection tidak ditemukan.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<InspectionDetailDto>(
                    Success: true,
                    Message: "Inspection retrieved successfully.",
                    Data: data));
        }

        [HttpGet("{vehicleId:long}/image")]
        public async Task<ActionResult<ApiResponse<FileAccessDto>>> GetVehicleImage([FromRoute] long vehicleId, CancellationToken ct)
        {
            var data = await inspectionService.GetVehicleImage(vehicleId, ct);

            if (data is null)
            {
                return NotFound(
                    new ApiResponse<FileAccessDto>(
                        Success: false,
                        Message: "Vehicle image tidak ditemukan.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<FileAccessDto>(
                    Success: true,
                    Message: "Vehicle image retrieved successfully.",
                    Data: data));
        }

        [HttpGet("{id:long}/scoring")]
        public async Task<ActionResult<ApiResponse<InspectionScroingDetailDto>>> GetScoringById([FromRoute] long id, CancellationToken ct)
        {
            var data = await inspectionService.GetScoring(id, ct);

            if (data is null)
            {
                return NotFound(
                    new ApiResponse<InspectionScroingDetailDto>(
                        Success: false,
                        Message: "Inspection scroing not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<InspectionScroingDetailDto>(
                    Success: true,
                    Message: "Inspection scoring successfully.",
                    Data: data));
        }

        [HttpGet("{id:long}/scoring/results")]
        public async Task<ActionResult<ApiResponse<InspectionScoringResultDto>>> GetScoringResults([FromRoute] long id, CancellationToken ct)
        {
            var data = await inspectionService.GetScoringResults(id, ct);

            if (data is null)
            {
                return NotFound(
                    new ApiResponse<InspectionScoringResultDto>(
                        Success: false,
                        Message: "Inspection scroing not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<InspectionScoringResultDto>(
                    Success: true,
                    Message: "Inspection scoring successfully.",
                    Data: data));
        }

        [HttpGet("{id:long}/scoring/items/{resultId:long}/photos")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<FileAccessDto>>>> GetScoringPhotos([FromRoute] long id,[FromRoute] long resultId, CancellationToken ct)
        {
            var data = await inspectionService.GetScoringPhotos(id, resultId, ct);

            return Ok(
                new ApiResponse<IReadOnlyList<FileAccessDto>>(
                    Success: true,
                    Message: "Inspection photos retrieved successfully.",
                    Data: data));
        }

        [HttpGet("{id:long}/scoring/damages")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<InspectionScoringDamageDto>>>> GetScoringDamages([FromRoute] long id, CancellationToken ct)
        {
            var data = await inspectionService.GetScoringDamages(id, ct);

            if (data is null)
            {
                return NotFound(
                    new ApiResponse<IReadOnlyList<InspectionScoringDamageDto>>(
                        Success: false,
                        Message: "Inspection damage not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<IReadOnlyList<InspectionScoringDamageDto>>(
                    Success: true,
                    Message: "Inspection damage successfully.",
                    Data: data));
        }

        [HttpPut("{id:long}/scoring/start")]
        public async Task<ActionResult<ApiResponse>> StartScoring([FromRoute] long id,CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            await inspectionService.StartScoring(id, username, ct);

            return Ok(ApiResponse.SuccessResponse("Scoring started successfully."));
        }

        [HttpPut("{id:long}/scoring/submit")]
        public async Task<ActionResult<ApiResponse>> SubmitScoring([FromRoute] long id, [FromBody] InspectionSubmitScoringRequest request, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");
            
            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.SubmitScoring(id, request, username, ct);

            return Ok(ApiResponse.SuccessResponse("Scoring submitted successfully."));
        }

        [HttpPut("{id:long}/scoring/approval")]
        public async Task<ActionResult<ApiResponse>> ApprovalScoring([FromRoute] long id, [FromBody] InspectionApprovalScoringRequest request, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_APPROVAL_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.ApprovalScoring(id, request, username, ct);

            return Ok(ApiResponse.SuccessResponse("Scoring approval successfully."));
        }

        [HttpPut("{id:long}/scoring/reject")]
        public async Task<ActionResult<ApiResponse>> RejectScoring([FromRoute] long id, [FromBody] InspectionApprovalScoringRequest request, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_APPROVAL_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.RejectScoring(id, request, username, ct);

            return Ok(ApiResponse.SuccessResponse("Scoring rejection requested successfully."));
        }

        [HttpPut("{id:long}/scoring/revision")]
        public async Task<ActionResult<ApiResponse>> RevisionScoring([FromRoute] long id, [FromBody] InspectionApprovalScoringRequest request, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_APPROVAL_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.RevisionScoring(id, request, username, ct);

            return Ok(ApiResponse.SuccessResponse("Scoring revision requested successfully."));
        }



        [HttpPost("{id:long}/report/generate")]
        public async Task<ActionResult<ApiResponse<InspectionReportGenerateResponse>>> ReportGenerate([FromRoute] long id, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_APPROVAL_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            var data = await inspectionReportService.ReportGenerate(id, username, ct);

            if (data is null)
            {
                return NotFound(
                    new ApiResponse<InspectionReportGenerateResponse>(
                        Success: false,
                        Message: "Inspection preview not found.",
                        Data: null));
            }

            return Ok(
                new ApiResponse<InspectionReportGenerateResponse>(
                    Success: true,
                    Message: "Inspection preview successfully.",
                    Data: data));
        }

        [HttpGet("{id:long}/generate/report-inspection")]
        public async Task<IActionResult> GenerateInspectionReport([FromRoute] long id,CancellationToken ct)
        {
            var pdf = await inspectionReportService.GenerateReportInspectionAsync(id, ct);

            return File(pdf,"application/pdf", $"inspection-report-{id}.pdf");
        }

        [HttpGet("{id:long}/generate/sertificate")]
        public async Task<IActionResult> GenerateSertificate([FromRoute] long id, CancellationToken ct)
        {
            var pdf = await inspectionReportService.GenerateSertificateAsync(id, ct);

            return File(pdf, "application/pdf", $"inspection-sertificate-{id}.pdf");
        }

        [HttpPut("{id:long}/items/{itemId:long}")]
        public async Task<ActionResult<ApiResponse>> ItemUpdate([FromRoute] long id, [FromRoute] long itemId, [FromBody] InspectionItemUpdateRequest request, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.ItemUpdate(id, itemId, username, request, ct);

            return Ok(ApiResponse.SuccessResponse("Inspection item updated successfully."));
        }

        [HttpPut("{id:long}/tires")]
        public async Task<ActionResult<ApiResponse>> TireUpdate([FromRoute] long id, [FromBody] InspectionTireRequest request,CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.TireUpdate(id, username, request, ct);

            return Ok(
                ApiResponse.SuccessResponse(
                    "Tire inspection items updated successfully."));
        }

        [HttpGet("{id:long}/items/{itemId:long}/photo/download")]
        public async Task<IActionResult> DownloadScoringPhoto([FromRoute] long id, long itemId, CancellationToken ct)
        {
            var file = await inspectionService.GetItemPhoto(id,itemId,ct);

            if (file is null)
                return NotFound();

            return File(
                file.Stream,
                file.ContentType,
                file.FileName);
        }

        [HttpPut("{id:long}/items/{itemId:long}/photo")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse>> ItemPhotoUpdate([FromRoute] long id, [FromRoute] long itemId, [FromForm] InspectionPhotoUpdateRequest request, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.ItemPhotoUpdate(id, username, itemId, request, ct);

            return Ok(
                ApiResponse.SuccessResponse(
                    "Tire inspection items updated successfully."));
        }

        [HttpPost("{id:long}/damages")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse>> DamageAddfe([FromRoute] long id, [FromForm] DamageAddRequest request, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.DamageAdd(id, username, request, ct);

            return Ok(ApiResponse.SuccessResponse("Damage added successfully."));
        }

        [HttpPatch("{id:long}/damages/{damageId:long}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse>> DamageUpdate([FromRoute] long id, [FromRoute] long damageId, [FromForm] DamageUpdateRequest request, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.DamageUpdate(id, damageId, username, request, ct);

            return Ok(ApiResponse.SuccessResponse("Damage updated successfully."));
        }

        [HttpGet("{id:long}/damages/{damageId:long}/photo/download")]
        public async Task<IActionResult> DownloadDamagePhoto([FromRoute] long id, long damageId, CancellationToken ct)
        {
            var file = await inspectionService.GetDamagePhoto(id, damageId, ct);

            if (file is null)
                return NotFound();

            return File(
                file.Stream,
                file.ContentType,
                file.FileName);
        }

        [HttpGet("{id:long}/vehicle/{vehicleId:long}/photo/download")]
        public async Task<IActionResult> DownloadVehiclePhoto([FromRoute] long id, long vehicleId, CancellationToken ct)
        {
            var file = await inspectionService.DownloadVehiclePhoto(id, vehicleId, ct);

            if (file is null)
                return NotFound();

            return File(
                file.Stream,
                file.ContentType,
                file.FileName);
        }


        [HttpPatch("{id:long}/vehicle/{vehicleId:long}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse>> VehicleUpdate([FromRoute] long id, [FromRoute] long vehicleId, [FromForm] VehicleUpdateRequest request, CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_SCORING.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.VehicleUpdate(id, vehicleId, username, request, ct);

            return Ok(ApiResponse.SuccessResponse("Damage updated successfully."));
        }

        [HttpPost("{id:long}/send-report")]
        public async Task<ActionResult<ApiResponse>> SendReport([FromRoute] long id,CancellationToken ct)
        {
            var username = User.FindFirstValue("username");

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized(
                    new ApiResponse(
                        Success: false,
                        Message: "User identity not found."));
            }

            var userLevel = User.FindFirstValue("userlevel");

            if (!UserLevelCode.ALLOWED_SEND_REPORT.Contains(userLevel))
            {
                return Forbid();
            }

            await inspectionService.SendReport(id, username, ct);

            return Ok(ApiResponse.SuccessResponse("Email laporan inspeksi berhasil dikirim."));
        }

        [HttpGet("{id:long}/report/download")]
        public async Task<IActionResult> ReportDownload([FromRoute] long id, CancellationToken ct)
        {
            var file = await inspectionService.ReportDownload(id, ct);

            if (file is null)
                return NotFound();

            return File(
                file.Stream,
                file.ContentType,
                file.FileName);
        }

        [HttpGet("{id:long}/certificate/download")]
        public async Task<IActionResult> CertificateDownload([FromRoute] long id, CancellationToken ct)
        {
            var file = await inspectionService.CertificateDownload(id, ct);

            if (file is null)
                return NotFound();

            return File(
                file.Stream,
                file.ContentType,
                file.FileName);
        }

    }
}
