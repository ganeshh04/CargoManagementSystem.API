using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.Warehouse.DTOs;
using CargoManagementSystem.API.Modules.Warehouse.Models;
using CargoManagementSystem.API.Modules.Warehouse.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.Warehouse.Controllers
{
    [ApiController]
    [Route("api/warehouse")]
    [Authorize]
    public class WarehouseController : ControllerBase
    {
        private readonly WarehouseService _service;

        public WarehouseController(WarehouseService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/warehouse
        /// Optional: ?status=CheckedIn
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<WarehouseCargoResponseDto>>>> GetAll(
            [FromQuery] WarehouseStatus? status)
        {
            var records = await _service.GetAll(status);
            var dtos = records.Select(WarehouseCargoResponseDto.From).ToList();

            return Ok(ApiResponse<List<WarehouseCargoResponseDto>>.Ok(
                dtos, $"{dtos.Count} records found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/warehouse/{id}</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<WarehouseCargoResponseDto>>> GetById(int id)
        {
            var record = await _service.GetById(id);
            return Ok(ApiResponse<WarehouseCargoResponseDto>.Ok(
                WarehouseCargoResponseDto.From(record)));
        }

        // ── GET BY BOOKING ────────────────────────────────────────

        /// <summary>GET /api/warehouse/booking/{bookingId}</summary>
        [HttpGet("booking/{bookingId:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<WarehouseCargoResponseDto>>> GetByBooking(
            int bookingId)
        {
            var record = await _service.GetByBooking(bookingId);
            return Ok(ApiResponse<WarehouseCargoResponseDto>.Ok(
                WarehouseCargoResponseDto.From(record)));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/warehouse/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<WarehouseSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<WarehouseSummaryDto>.Ok(summary));
        }

        // ── CHECK IN ──────────────────────────────────────────────

        /// <summary>
        /// POST /api/warehouse/checkin
        /// Body: { "bookingId": 1, "storageLocation": "Bay A-12", "checkedInBy": "Ali Hassan" }
        /// </summary>
        [HttpPost("checkin")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<WarehouseCargoResponseDto>>> CheckIn(
            [FromBody] CargoCheckInDto dto)
        {
            var cargo = await _service.CheckIn(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = cargo.Id },
                ApiResponse<WarehouseCargoResponseDto>.Ok(
                    WarehouseCargoResponseDto.From(cargo),
                    $"Cargo checked in at {cargo.StorageLocation}."));
        }

        // ── SCAN ──────────────────────────────────────────────────

        /// <summary>POST /api/warehouse/scan/{bookingId}</summary>
        [HttpPost("scan/{bookingId:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<object>>> Scan(int bookingId)
        {
            var message = await _service.Scan(bookingId);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── REPORT DAMAGE ─────────────────────────────────────────

        /// <summary>
        /// POST /api/warehouse/damage
        /// Body: { "bookingId": 1, "remarks": "Box crushed on one side", "description": "..." }
        /// </summary>
        [HttpPost("damage")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<object>>> Damage(
            [FromBody] DamageReportDto dto)
        {
            var message = await _service.ReportDamage(dto);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── MARK READY FOR LOADING ────────────────────────────────

        /// <summary>POST /api/warehouse/ready/{bookingId}</summary>
        [HttpPost("ready/{bookingId:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<object>>> MarkReady(int bookingId)
        {
            var message = await _service.MarkReadyForLoading(bookingId);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── RELEASE ───────────────────────────────────────────────

        /// <summary>POST /api/warehouse/release/{bookingId}</summary>
        [HttpPost("release/{bookingId:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> Release(int bookingId)
        {
            var message = await _service.Release(bookingId);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── UPDATE LOCATION ───────────────────────────────────────

        /// <summary>
        /// PATCH /api/warehouse/{bookingId}/location
        /// Body: { "storageLocation": "Bay C-05" }
        /// </summary>
        [HttpPatch("{bookingId:int}/location")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<WarehouseCargoResponseDto>>> UpdateLocation(
            int bookingId,
            [FromBody] UpdateStorageLocationDto dto)
        {
            var cargo = await _service.UpdateLocation(bookingId, dto);
            return Ok(ApiResponse<WarehouseCargoResponseDto>.Ok(
                WarehouseCargoResponseDto.From(cargo),
                $"Cargo moved to {cargo.StorageLocation}."));
        }
    }
}
