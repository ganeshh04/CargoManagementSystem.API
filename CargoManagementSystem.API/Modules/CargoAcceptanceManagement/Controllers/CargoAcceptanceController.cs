using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.DTOs;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Controllers
{
    [ApiController]
    [Route("api/cargo-acceptance")]
    [Authorize]
    public class CargoAcceptanceController : ControllerBase
    {
        private readonly CargoAcceptanceService _service;

        public CargoAcceptanceController(CargoAcceptanceService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/cargo-acceptance
        /// Optional: ?status=Accepted
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<CargoAcceptanceResponseDto>>>> GetAll(
            [FromQuery] AcceptanceStatus? status)
        {
            var records = await _service.GetAll(status);
            var dtos = records.Select(CargoAcceptanceResponseDto.From).ToList();

            return Ok(ApiResponse<List<CargoAcceptanceResponseDto>>.Ok(
                dtos, $"{dtos.Count} records found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/cargo-acceptance/{id}</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<CargoAcceptanceResponseDto>>> GetById(
            int id)
        {
            var record = await _service.GetById(id);
            return Ok(ApiResponse<CargoAcceptanceResponseDto>.Ok(
                CargoAcceptanceResponseDto.From(record)));
        }

        // ── GET BY BOOKING ────────────────────────────────────────

        /// <summary>GET /api/cargo-acceptance/booking/{bookingId}</summary>
        [HttpGet("booking/{bookingId:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<CargoAcceptanceResponseDto>>> GetByBooking(
            int bookingId)
        {
            var record = await _service.GetByBooking(bookingId);
            return Ok(ApiResponse<CargoAcceptanceResponseDto>.Ok(
                CargoAcceptanceResponseDto.From(record)));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/cargo-acceptance/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<AcceptanceSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<AcceptanceSummaryDto>.Ok(summary));
        }

        // ── ACCEPT ────────────────────────────────────────────────

        /// <summary>
        /// POST /api/cargo-acceptance
        /// Runs IATA checklist and accepts/rejects cargo
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<CargoAcceptanceResponseDto>>> Accept(
            [FromBody] CargoAcceptanceDto dto)
        {
            var record = await _service.Accept(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = record.Id },
                ApiResponse<CargoAcceptanceResponseDto>.Ok(
                    CargoAcceptanceResponseDto.From(record),
                    record.Status == AcceptanceStatus.Accepted
                        ? $"✅ Cargo accepted. All 5/5 checks passed."
                        : record.Status == AcceptanceStatus.PartialAcceptance
                            ? $"⚠️ Partial acceptance. Review required."
                            : $"❌ Cargo rejected. {record.RejectionReason}"));
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        /// <summary>PATCH /api/cargo-acceptance/{id}/status</summary>
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<CargoAcceptanceResponseDto>>> UpdateStatus(
            int id,
            [FromBody] UpdateAcceptanceStatusDto dto)
        {
            var record = await _service.UpdateStatus(id, dto);
            return Ok(ApiResponse<CargoAcceptanceResponseDto>.Ok(
                CargoAcceptanceResponseDto.From(record),
                $"Status updated to {dto.Status}."));
        }
    }
}
