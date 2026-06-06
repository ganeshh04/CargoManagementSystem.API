using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.FlightManagement.DTOs;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.FlightManagement.Controllers
{
    [ApiController]
    [Route("api/flights")]
    [Authorize]
    public class FlightController : ControllerBase
    {
        private readonly FlightService _service;

        public FlightController(FlightService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/flights
        /// Optional: ?status=Scheduled&origin=KUL&destination=LHR&date=2024-06-01
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<FlightResponseDto>>>> GetAll(
            [FromQuery] FlightStatus? status,
            [FromQuery] string? origin,
            [FromQuery] string? destination,
            [FromQuery] DateTime? date)
        {
            var flights = await _service.GetFlights(status, origin, destination, date);
            var dtos = flights.Select(FlightResponseDto.From).ToList();

            return Ok(ApiResponse<List<FlightResponseDto>>.Ok(
                dtos, $"{dtos.Count} flights found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/flights/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<FlightResponseDto>>> GetById(int id)
        {
            var flight = await _service.GetById(id);
            return Ok(ApiResponse<FlightResponseDto>.Ok(
                FlightResponseDto.From(flight)));
        }

        // ── GET CAPACITY ──────────────────────────────────────────

        /// <summary>GET /api/flights/{id}/capacity</summary>
        [HttpGet("{id:int}/capacity")]
        public async Task<ActionResult<ApiResponse<FlightCapacityDto>>> GetCapacity(int id)
        {
            var capacity = await _service.GetCapacity(id);
            return Ok(ApiResponse<FlightCapacityDto>.Ok(capacity));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/flights/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<FlightSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<FlightSummaryDto>.Ok(summary));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/flights</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<FlightResponseDto>>> Create(
            [FromBody] CreateFlightDto dto)
        {
            var flight = await _service.CreateFlight(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = flight.Id },
                ApiResponse<FlightResponseDto>.Ok(
                    FlightResponseDto.From(flight),
                    $"Flight {flight.FlightNumber} created successfully."));
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        /// <summary>
        /// PATCH /api/flights/{id}/status
        /// Body: { "status": "Boarding", "remarks": "On time" }
        /// </summary>
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<FlightResponseDto>>> UpdateStatus(
            int id,
            [FromBody] UpdateFlightStatusDto dto)
        {
            var flight = await _service.UpdateStatus(id, dto);
            return Ok(ApiResponse<FlightResponseDto>.Ok(
                FlightResponseDto.From(flight),
                $"Flight status updated to {dto.Status}."));
        }

        // ── UPDATE SCHEDULE ───────────────────────────────────────

        /// <summary>
        /// PUT /api/flights/{id}/schedule
        /// Body: { "departureTime": "...", "arrivalTime": "..." }
        /// </summary>
        [HttpPut("{id:int}/schedule")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<FlightResponseDto>>> UpdateSchedule(
            int id,
            [FromBody] UpdateFlightDto dto)
        {
            var flight = await _service.UpdateSchedule(id, dto);
            return Ok(ApiResponse<FlightResponseDto>.Ok(
                FlightResponseDto.From(flight),
                "Flight schedule updated."));
        }

        // ── CANCEL ────────────────────────────────────────────────

        /// <summary>DELETE /api/flights/{id}/cancel</summary>
        [HttpDelete("{id:int}/cancel")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> Cancel(int id)
        {
            var message = await _service.Cancel(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }
    }
}
