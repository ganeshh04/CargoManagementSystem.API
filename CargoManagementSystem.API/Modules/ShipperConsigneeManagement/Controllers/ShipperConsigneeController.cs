using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.DTOs;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Controllers
{
    [ApiController]
    [Route("api/shippers")]
    [Authorize]
    public class ShipperConsigneeController : ControllerBase
    {
        private readonly ShipperConsigneeService _service;

        public ShipperConsigneeController(ShipperConsigneeService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>GET /api/shippers</summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<ShipperConsigneeResponseDto>>>> GetAll()
        {
            var records = await _service.GetAll();
            var dtos = records.Select(ShipperConsigneeResponseDto.From).ToList();

            return Ok(ApiResponse<List<ShipperConsigneeResponseDto>>.Ok(
                dtos, $"{dtos.Count} records found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/shippers/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<ShipperConsigneeResponseDto>>> GetById(
            int id)
        {
            var record = await _service.GetById(id);
            return Ok(ApiResponse<ShipperConsigneeResponseDto>.Ok(
                ShipperConsigneeResponseDto.From(record)));
        }

        // ── GET BY BOOKING ────────────────────────────────────────

        /// <summary>GET /api/shippers/booking/{bookingId}</summary>
        [HttpGet("booking/{bookingId:int}")]
        public async Task<ActionResult<ApiResponse<ShipperConsigneeResponseDto>>> GetByBooking(
            int bookingId)
        {
            var record = await _service.GetByBooking(bookingId);
            return Ok(ApiResponse<ShipperConsigneeResponseDto>.Ok(
                ShipperConsigneeResponseDto.From(record)));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/shippers</summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ShipperConsigneeResponseDto>>> Create(
            [FromBody] CreateShipperConsigneeDto dto)
        {
            var record = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = record.Id },
                ApiResponse<ShipperConsigneeResponseDto>.Ok(
                    ShipperConsigneeResponseDto.From(record),
                    "Shipper/Consignee details saved successfully."));
        }

        // ── UPDATE ────────────────────────────────────────────────

        /// <summary>PUT /api/shippers/{id}</summary>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<ShipperConsigneeResponseDto>>> Update(
            int id,
            [FromBody] UpdateShipperConsigneeDto dto)
        {
            var record = await _service.Update(id, dto);
            return Ok(ApiResponse<ShipperConsigneeResponseDto>.Ok(
                ShipperConsigneeResponseDto.From(record),
                "Shipper/Consignee details updated."));
        }

        // ── DELETE ────────────────────────────────────────────────

        /// <summary>DELETE /api/shippers/{id}</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var message = await _service.Delete(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }
    }
}
