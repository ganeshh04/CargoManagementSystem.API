using CargoManagementSystem.API.Modules.RevenueManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.RevenueManagement.Controllers
{
    [ApiController]
    [Route("api/revenue")]
    [Authorize]
    public class RevenueController
        : ControllerBase
    {
        private readonly
        RevenueService
        _service;

        public RevenueController(
            RevenueService service)
        {
            _service = service;
        }

        [HttpGet("summary")]

        [Authorize(
        Roles = "Admin")]
        public async Task<IActionResult>
        Summary()
        {
            return Ok(
            await _service
            .GetRevenueSummary());
        }

        [HttpGet("flight")]

        public async Task<IActionResult>
        FlightRevenue()
        {
            return Ok(
            await _service
            .GetFlightRevenue());
        }

        [HttpGet(
        "profitability")]

        public async Task<IActionResult>
        Profitability()
        {
            return Ok(
            await _service
            .GetCargoProfitability());
        }
    }
}