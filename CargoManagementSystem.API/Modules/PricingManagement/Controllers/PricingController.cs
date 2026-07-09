using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.PricingManagement.DTOs;
using CargoManagementSystem.API.Modules.PricingManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static CargoManagementSystem.API.Modules.PricingManagement.DTOs.PricingResponseDto;

namespace CargoManagementSystem.API.Modules.PricingManagement.Controllers
{
    [ApiController]
    [Route("api/pricing")]
    [Authorize]
    public class PricingController : ControllerBase
    {
        private readonly PricingService _service;

        public PricingController(PricingService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>GET /api/pricing</summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<List<PricingResponseDto>>>> GetAll()
        {
            var pricings = await _service.GetAll();
            var dtos = pricings.Select(PricingResponseDto.From).ToList();

            return Ok(ApiResponse<List<PricingResponseDto>>.Ok(
                dtos, $"{dtos.Count} pricing records found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/pricing/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<PricingResponseDto>>> GetById(int id)
        {
            var pricing = await _service.GetById(id);
            return Ok(ApiResponse<PricingResponseDto>.Ok(
                PricingResponseDto.From(pricing)));
        }

        // ── GET BY BOOKING ────────────────────────────────────────

        /// <summary>GET /api/pricing/booking/{bookingId}</summary>
        [HttpGet("booking/{bookingId:int}")]
        public async Task<ActionResult<ApiResponse<PricingResponseDto>>> GetByBooking(
            int bookingId)
        {
            var pricing = await _service.GetByBooking(bookingId);
            return Ok(ApiResponse<PricingResponseDto>.Ok(
                PricingResponseDto.From(pricing)));
        }

        // ── GET QUOTE (no save) ───────────────────────────────────

        /// <summary>
        /// GET /api/pricing/quote/{bookingId}?ratePerKg=15&fuelPercentage=16.67&taxPercentage=6
        /// Returns a price estimate without saving
        /// </summary>
        [HttpGet("quote/{bookingId:int}")]
        public async Task<ActionResult<ApiResponse<PricingQuoteDto>>> GetQuote(
            int bookingId,
            [FromQuery] decimal ratePerKg = 15,
            [FromQuery] decimal fuelPercentage = 16.67m,
            [FromQuery] decimal taxPercentage = 6,
            [FromQuery] decimal securityPercentage = 5,
            [FromQuery] string currency = "USD")
        {
            var quote = await _service.GetQuote(
                bookingId, ratePerKg,
                fuelPercentage, taxPercentage,
                securityPercentage, currency);

            return Ok(ApiResponse<PricingQuoteDto>.Ok(
                quote, "Price quote generated."));
        }


        // ── CALCULATE & SAVE ──────────────────────────────────────

        /// <summary>
        /// POST /api/pricing/calculate
        /// Calculates and saves pricing for a booking
        /// </summary>
        [HttpPost("calculate")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<PricingResponseDto>>> Calculate(
            [FromBody] PricingDto dto)
        {
            var pricing = await _service.Calculate(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = pricing.Id },
                ApiResponse<PricingResponseDto>.Ok(
                    PricingResponseDto.From(pricing),
                    $"Pricing calculated: {pricing.TotalAmount:N2} {pricing.Currency}."));
        }

        // ── RECALCULATE ───────────────────────────────────────────

        /// <summary>
        /// PUT /api/pricing/recalculate/{bookingId}
        /// Recalculates pricing with new rates
        /// </summary>
        [HttpPut("recalculate/{bookingId:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<PricingResponseDto>>> Recalculate(
            int bookingId,
            [FromBody] RecalculatePricingDto dto)
        {
            var pricing = await _service.Recalculate(bookingId, dto);
            return Ok(ApiResponse<PricingResponseDto>.Ok(
                PricingResponseDto.From(pricing),
                $"Pricing recalculated: {pricing.TotalAmount:N2} {pricing.Currency}."));
        }
    }
}