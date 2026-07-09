using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.RevenueManagement.DTOs;
using CargoManagementSystem.API.Modules.RevenueManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.RevenueManagement.Controllers
{
    [ApiController]
    [Route("api/revenue")]
    [Authorize]
    public class RevenueController : ControllerBase
    {
        private readonly RevenueService _service;

        public RevenueController(RevenueService service)
        {
            _service = service;
        }

        // ── SUMMARY ───────────────────────────────────────────────

        /// <summary>GET /api/revenue/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<RevenueSummaryDto>>> Summary()
        {
            var summary = await _service.GetRevenueSummary();
            return Ok(ApiResponse<RevenueSummaryDto>.Ok(summary));
        }

        // ── BY FLIGHT ─────────────────────────────────────────────

        /// <summary>GET /api/revenue/by-flight</summary>
        [HttpGet("by-flight")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<List<FlightRevenueDto>>>> FlightRevenue()
        {
            var data = await _service.GetFlightRevenue();
            return Ok(ApiResponse<List<FlightRevenueDto>>.Ok(
                data, $"Revenue data for {data.Count} flights."));
        }

        // ── PROFITABILITY ─────────────────────────────────────────

        /// <summary>GET /api/revenue/profitability</summary>
        [HttpGet("profitability")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<List<CargoProfitabilityDto>>>> Profitability()
        {
            var data = await _service.GetCargoProfitability();
            return Ok(ApiResponse<List<CargoProfitabilityDto>>.Ok(
                data, $"Profitability data for {data.Count} shipments."));
        }

        // ── MONTHLY ───────────────────────────────────────────────

        /// <summary>GET /api/revenue/monthly/{year}</summary>
        [HttpGet("monthly/{year:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<List<MonthlyRevenueDto>>>> Monthly(int year)
        {
            var data = await _service.GetMonthlyRevenue(year);
            return Ok(ApiResponse<List<MonthlyRevenueDto>>.Ok(data));
        }
    }
}
