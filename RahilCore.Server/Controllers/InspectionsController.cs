using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RahilCore.Application.Common.DTOs;
using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Inspections.DTOs;
using RahilCore.Application.Features.Inspections.Queries;
using RahilCore.Application.Features.Orders;
using RahilCore.Server.Contracts.Common;

namespace RahilCore.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InspectionsController(IInspectionService inspectionService) : ControllerBase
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
            var options = await inspectionService.GetFilterOptionsAsync(ct);

            return Ok(
                new ApiResponse<InspectionFilterOptions>(
                    Success: true,
                    Message: "Inspection filter options retrieved successfully.",
                    Data: options));
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResponse<InspectionDetailDto>>> GetById(long id, CancellationToken ct)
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
        public async Task<ActionResult<ApiResponse<InspectionScroingDetailDto>>> GetScoringById(long id, CancellationToken ct)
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
    }
}
