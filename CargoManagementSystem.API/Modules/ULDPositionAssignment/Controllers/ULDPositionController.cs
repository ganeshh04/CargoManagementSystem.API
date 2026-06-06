using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules
.ULDPositionAssignment.DTOs;
using CargoManagementSystem.API.Modules
.ULDPositionAssignment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules
.ULDPositionAssignment.Controllers
{
    [ApiController]
    [Route("api/uld-positions")]
    [Authorize]
    public class ULDPositionController : ControllerBase
    {

        private readonly ULDPositionService _service;

        public ULDPositionController(ULDPositionService service)
        {
            _service = service;
        }
        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/uld-positions
        /// Optional: ?aircraftId=1&isOccupied=false
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<ULDPositionResponseDto>>>> GetAll(
            [FromQuery] int? aircraftId,
            [FromQuery] bool? isOccupied)
        {
            var positions = await _service.GetAll(aircraftId, isOccupied);
            var dtos = positions.Select(ULDPositionResponseDto.From).ToList();

            return Ok(ApiResponse<List<ULDPositionResponseDto>>.Ok(
                dtos, $"{dtos.Count} positions found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/uld-positions/{id}</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<ULDPositionResponseDto>>> GetById(int id)
        {
            var position = await _service.GetById(id);
            return Ok(ApiResponse<ULDPositionResponseDto>.Ok(
                ULDPositionResponseDto.From(position)));
        }


        // ── GET AVAILABLE ─────────────────────────────────────────

        /// <summary>GET /api/uld-positions/available/{aircraftId}</summary>
        [HttpGet("available/{aircraftId:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<ULDPositionResponseDto>>>> GetAvailable(
            int aircraftId)
        {
            var positions = await _service.GetAvailable(aircraftId);
            var dtos = positions.Select(ULDPositionResponseDto.From).ToList();

            return Ok(ApiResponse<List<ULDPositionResponseDto>>.Ok(
                dtos, $"{dtos.Count} positions available."));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/uld-positions/summary?aircraftId=1</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<ULDPositionSummaryDto>>> Summary(
            [FromQuery] int? aircraftId)
        {
            var summary = await _service.GetSummary(aircraftId);
            return Ok(ApiResponse<ULDPositionSummaryDto>.Ok(summary));
        }

        // ── CREATE POSITION ───────────────────────────────────────

        /// <summary>POST /api/uld-positions</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<ULDPositionResponseDto>>> Create(
            [FromBody] CreateULDPositionDto dto)
        {
            var position = await _service.CreatePosition(dto);
            return CreatedAtAction(
                nameof(GetById),
                new { id = position.Id },
                ApiResponse<ULDPositionResponseDto>.Ok(
                    ULDPositionResponseDto.From(position),
                    $"Position {position.PositionCode} created."));
        }

        // ── ASSIGN ────────────────────────────────────────────────

        /// <summary>
        /// POST /api/uld-positions/assign
        /// Body: { "uldId": 1, "positionId": 2 }
        /// </summary>
        [HttpPost("assign")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<object>>> Assign(
            [FromBody] AssignULDPositionDto dto)
        {
            var message = await _service.Assign(dto);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── UNASSIGN ──────────────────────────────────────────────

        /// <summary>DELETE /api/uld-positions/{id}/unassign</summary>
        [HttpDelete("{id:int}/unassign")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> Unassign(int id)
        {
            var message = await _service.Unassign(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

    }
}