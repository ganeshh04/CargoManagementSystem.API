using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.AircraftMaster.DTOs;
using CargoManagementSystem.API.Modules.AircraftMaster.Models;
using CargoManagementSystem.API.Modules.AircraftMaster.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.AircraftMaster.Controllers
{
    [ApiController]
    [Route("api/aircraft")]
    [Authorize]
    public class AircraftController : ControllerBase
    {
        private readonly AircraftService _service;

        public AircraftController(AircraftService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/aircraft
        /// Optional: ?isActive=true&aircraftType=Boeing
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<AircraftResponseDto>>>> GetAll(
            [FromQuery] bool? isActive,
            [FromQuery] string? aircraftType)
        {
            var aircrafts = await _service.GetAll(isActive, aircraftType);
            var dtos = aircrafts.Select(AircraftResponseDto.From).ToList();

            return Ok(ApiResponse<List<AircraftResponseDto>>.Ok(
                dtos, $"{dtos.Count} aircraft found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/aircraft/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<AircraftResponseDto>>> GetById(int id)
        {
            var aircraft = await _service.GetById(id);
            return Ok(ApiResponse<AircraftResponseDto>.Ok(
                AircraftResponseDto.From(aircraft)));
        }

        // ── GET BY REGISTRATION ───────────────────────────────────

        /// <summary>GET /api/aircraft/registration/{regNumber}</summary>
        [HttpGet("registration/{regNumber}")]
        public async Task<ActionResult<ApiResponse<AircraftResponseDto>>> GetByRegistration(
            string regNumber)
        {
            var aircraft = await _service.GetByRegistration(regNumber);
            return Ok(ApiResponse<AircraftResponseDto>.Ok(
                AircraftResponseDto.From(aircraft)));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/aircraft/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<AircraftSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<AircraftSummaryDto>.Ok(summary));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/aircraft</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<AircraftResponseDto>>> Create(
            [FromBody] CreateAircraftDto dto)
        {
            var aircraft = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = aircraft.Id },
                ApiResponse<AircraftResponseDto>.Ok(
                    AircraftResponseDto.From(aircraft),
                    $"Aircraft {aircraft.RegistrationNumber} registered successfully."));
        }

        // ── UPDATE ────────────────────────────────────────────────

        /// <summary>PUT /api/aircraft/{id}</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<AircraftResponseDto>>> Update(
            int id,
            [FromBody] UpdateAircraftDto dto)
        {
            var aircraft = await _service.Update(id, dto);
            return Ok(ApiResponse<AircraftResponseDto>.Ok(
                AircraftResponseDto.From(aircraft),
                "Aircraft updated successfully."));
        }

        // ── DEACTIVATE ────────────────────────────────────────────

        /// <summary>DELETE /api/aircraft/{id}</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> Deactivate(int id)
        {
            var message = await _service.Deactivate(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── REACTIVATE ────────────────────────────────────────────

        /// <summary>PATCH /api/aircraft/{id}/reactivate</summary>
        [HttpPatch("{id:int}/reactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> Reactivate(int id)
        {
            var message = await _service.Reactivate(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }
    }
}
