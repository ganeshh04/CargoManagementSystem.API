using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.AirportMaster.DTOs;
using CargoManagementSystem.API.Modules.AirportMaster.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.AirportMaster.Controllers
{
    [ApiController]
    [Route("api/airports")]
    [Authorize]
    public class AirportController : ControllerBase
    {
        private readonly AirportService _service;

        public AirportController(AirportService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/airports
        /// Optional: ?isActive=true&country=Malaysia&hasCargoFacility=true
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<List<AirportResponseDto>>>> GetAll(
            [FromQuery] bool? isActive,
            [FromQuery] string? country,
            [FromQuery] bool? hasCargoFacility)
        {
            var airports = await _service.GetAll(isActive, country, hasCargoFacility);
            var dtos = airports.Select(AirportResponseDto.From).ToList();

            return Ok(ApiResponse<List<AirportResponseDto>>.Ok(
                dtos, $"{dtos.Count} airports found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/airports/{id}</summary>
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AirportResponseDto>>> GetById(int id)
        {
            var airport = await _service.GetById(id);
            return Ok(ApiResponse<AirportResponseDto>.Ok(
                AirportResponseDto.From(airport)));
        }

        // ── GET BY CODE ───────────────────────────────────────────

        /// <summary>GET /api/airports/code/KUL</summary>
        [HttpGet("code/{code}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AirportResponseDto>>> GetByCode(
            string code)
        {
            var airport = await _service.GetByCode(code);
            return Ok(ApiResponse<AirportResponseDto>.Ok(
                AirportResponseDto.From(airport)));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/airports/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<AirportSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<AirportSummaryDto>.Ok(summary));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/airports</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<AirportResponseDto>>> Create(
            [FromBody] CreateAirportDto dto)
        {
            var airport = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = airport.Id },
                ApiResponse<AirportResponseDto>.Ok(
                    AirportResponseDto.From(airport),
                    $"Airport {airport.AirportCode} — {airport.AirportName} added successfully."));
        }

        // ── UPDATE ────────────────────────────────────────────────

        /// <summary>PUT /api/airports/{id}</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<AirportResponseDto>>> Update(
            int id,
            [FromBody] UpdateAirportDto dto)
        {
            var airport = await _service.Update(id, dto);
            return Ok(ApiResponse<AirportResponseDto>.Ok(
                AirportResponseDto.From(airport),
                "Airport updated successfully."));
        }

        // ── DEACTIVATE ────────────────────────────────────────────

        /// <summary>DELETE /api/airports/{id}</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> Deactivate(int id)
        {
            var message = await _service.Deactivate(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── REACTIVATE ────────────────────────────────────────────

        /// <summary>PATCH /api/airports/{id}/reactivate</summary>
        [HttpPatch("{id:int}/reactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> Reactivate(int id)
        {
            var message = await _service.Reactivate(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }
    }
}
