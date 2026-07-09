using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.DangerousGoods.DTOs;
using CargoManagementSystem.API.Modules.DangerousGoods.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.DangerousGoods.Controllers
{
    [ApiController]
    [Route("api/dangerous-goods")]
    [Authorize]
    public class DangerousGoodsController : ControllerBase
    {
        private readonly DangerousGoodsService _service;

        public DangerousGoodsController(DangerousGoodsService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/dangerous-goods
        /// Optional: ?approved=true
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<DangerousGoodsResponseDto>>>> GetAll(
            [FromQuery] bool? approved)
        {
            var records = await _service.GetAll(approved);
            var dtos = records.Select(DangerousGoodsResponseDto.From).ToList();

            return Ok(ApiResponse<List<DangerousGoodsResponseDto>>.Ok(
                dtos, $"{dtos.Count} records found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/dangerous-goods/{id}</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<DangerousGoodsResponseDto>>> GetById(int id)
        {
            var record = await _service.GetById(id);
            return Ok(ApiResponse<DangerousGoodsResponseDto>.Ok(
                DangerousGoodsResponseDto.From(record)));
        }

        // ── GET BY BOOKING ────────────────────────────────────────

        /// <summary>GET /api/dangerous-goods/booking/{bookingId}</summary>
        [HttpGet("booking/{bookingId:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<DangerousGoodsResponseDto>>> GetByBooking(
            int bookingId)
        {
            var record = await _service.GetByBooking(bookingId);
            return Ok(ApiResponse<DangerousGoodsResponseDto>.Ok(
                DangerousGoodsResponseDto.From(record)));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>
        /// POST /api/dangerous-goods
        /// Registers a DG declaration and validates the UN number against the forbidden list
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<DangerousGoodsResponseDto>>> Create(
            [FromBody] DangerousGoodsDto dto)
        {
            var dg = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = dg.Id },
                ApiResponse<DangerousGoodsResponseDto>.Ok(
                    DangerousGoodsResponseDto.From(dg),
                    dg.Approved
                        ? $"DG declaration approved for UN {dg.UNNumber}."
                        : $"⚠️ DG declaration REJECTED: {dg.RejectionReason}"));
        }
    }
}
