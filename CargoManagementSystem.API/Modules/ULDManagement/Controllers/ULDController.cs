using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.ULDManagement.DTOs;
using CargoManagementSystem.API.Modules.ULDManagement.Models;
using CargoManagementSystem.API.Modules.ULDManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.ULDManagement.Controllers
{
    [ApiController]
    [Route("api/ulds")]
    [Authorize]
    public class ULDController : ControllerBase
    {
        private readonly ULDService _service;

        public ULDController(ULDService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/ulds
        /// Optional: ?status=Available&flightId=1
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<ULDResponseDto>>>> GetAll(
            [FromQuery] ULDStatus? status,
            [FromQuery] int? flightId)
        {
            var ulds = await _service.GetAll(status, flightId);
            var dtos = ulds.Select(ULDResponseDto.From).ToList();

            return Ok(ApiResponse<List<ULDResponseDto>>.Ok(
                dtos, $"{dtos.Count} ULDs found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/ulds/{id}</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<ULDResponseDto>>> GetById(int id)
        {
            var uld = await _service.GetById(id);
            return Ok(ApiResponse<ULDResponseDto>.Ok(ULDResponseDto.From(uld)));
        }

        // ── GET BY ULD NUMBER ─────────────────────────────────────

        /// <summary>GET /api/ulds/number/PMC-1234-MH</summary>
        [HttpGet("number/{uldNumber}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<ULDResponseDto>>> GetByNumber(
            string uldNumber)
        {
            var uld = await _service.GetByULDNumber(uldNumber);
            return Ok(ApiResponse<ULDResponseDto>.Ok(ULDResponseDto.From(uld)));
        }

        // ── GET AVAILABLE ─────────────────────────────────────────

        /// <summary>GET /api/ulds/available</summary>
        [HttpGet("available")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<ULDResponseDto>>>> GetAvailable()
        {
            var ulds = await _service.GetAvailable();
            var dtos = ulds.Select(ULDResponseDto.From).ToList();

            return Ok(ApiResponse<List<ULDResponseDto>>.Ok(
                dtos, $"{dtos.Count} ULDs available."));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/ulds/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<ULDSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<ULDSummaryDto>.Ok(summary));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/ulds</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<ULDResponseDto>>> Create(
            [FromBody] CreateULDDto dto)
        {
            var uld = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = uld.Id },
                ApiResponse<ULDResponseDto>.Ok(
                    ULDResponseDto.From(uld),
                    $"ULD {uld.ULDNumber} created successfully."));
        }

        // ── ALLOCATE CARGO ────────────────────────────────────────

        /// <summary>
        /// POST /api/ulds/allocate
        /// Body: { "uldId": 1, "bookingId": 2 }
        /// </summary>
        [HttpPost("allocate")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<object>>> Allocate(
            [FromBody] AllocateBookingToULDDto dto)
        {
            var message = await _service.AllocateCargo(dto);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        /// <summary>
        /// PATCH /api/ulds/{id}/status
        /// Body: { "status": "Loaded" }
        /// </summary>
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<ULDResponseDto>>> UpdateStatus(
            int id,
            [FromBody] UpdateULDStatusDto dto)
        {
            var uld = await _service.UpdateStatus(id, dto);
            return Ok(ApiResponse<ULDResponseDto>.Ok(
                ULDResponseDto.From(uld),
                $"ULD status updated to {dto.Status}."));
        }

        // ── ASSIGN TO FLIGHT ──────────────────────────────────────

        /// <summary>
        /// PATCH /api/ulds/{id}/assign-flight/{flightId}
        /// </summary>
        [HttpPatch("{id:int}/assign-flight/{flightId:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> AssignToFlight(
            int id,
            int flightId)
        {
            var message = await _service.AssignToFlight(id, flightId);
            return Ok(ApiResponse<object>.Ok(null, message));
        }
    }
}
