using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.DTOs;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Controllers
{
    [ApiController]
    [Route("api/loading-zones")]
    [Authorize]
    public class AircraftLoadingZoneController : ControllerBase
    {
        private readonly AircraftLoadingZoneService _service;

        public AircraftLoadingZoneController(AircraftLoadingZoneService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>GET /api/loading-zones</summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<LoadingZoneResponseDto>>>> GetAll()
        {
            var zones = await _service.GetAll();
            var dtos = zones.Select(LoadingZoneResponseDto.From).ToList();

            return Ok(ApiResponse<List<LoadingZoneResponseDto>>.Ok(
                dtos, $"{dtos.Count} zones found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/loading-zones/{id}</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<LoadingZoneResponseDto>>> GetById(int id)
        {
            var zone = await _service.GetById(id);
            return Ok(ApiResponse<LoadingZoneResponseDto>.Ok(
                LoadingZoneResponseDto.From(zone)));
        }

        // ── GET FLIGHT SUMMARY ────────────────────────────────────

        /// <summary>
        /// GET /api/loading-zones/flight/{flightId}/summary
        /// Returns all zones for a flight with balance check
        /// </summary>
        [HttpGet("flight/{flightId:int}/summary")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<FlightZoneSummaryDto>>> FlightSummary(
            int flightId)
        {
            var summary = await _service.GetFlightZoneSummary(flightId);
            return Ok(ApiResponse<FlightZoneSummaryDto>.Ok(
                summary,
                summary.IsBalanced
                    ? "Aircraft weight distribution is balanced."
                    : "WARNING: Weight distribution is imbalanced."));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/loading-zones</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<LoadingZoneResponseDto>>> Create(
            [FromBody] CreateZoneDto dto)
        {
            var zone = await _service.CreateZone(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = zone.Id },
                ApiResponse<LoadingZoneResponseDto>.Ok(
                    LoadingZoneResponseDto.From(zone),
                    $"Zone {zone.Zone} created for flight."));
        }

        // ── ASSIGN ULD ────────────────────────────────────────────

        /// <summary>
        /// POST /api/loading-zones/assign
        /// Body: { "uldId": 1, "zoneId": 2 }
        /// </summary>
        [HttpPost("assign")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<object>>> Assign(
            [FromBody] AssignZoneDto dto)
        {
            var message = await _service.Assign(dto);
            return Ok(ApiResponse<object>.Ok(null, message));
        }
    }
}
