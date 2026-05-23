using CargoManagementSystem.API.Modules.WeightBalance.DTOs;
using CargoManagementSystem.API.Modules.WeightBalance.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.WeightBalance.Controllers
{
    [ApiController]
    [Route("api/weight-balance")]
    [Authorize]
    public class WeightBalanceController
        : ControllerBase
    {
        private readonly
        WeightBalanceService
        _service;

        public WeightBalanceController(
            WeightBalanceService service)
        {
            _service = service;
        }

        [HttpPost("assign")]

        [Authorize(
        Roles =
        "FlightPlanner")]

        public async Task<IActionResult>
        Assign(
        AssignULDZoneDto request)
        {
            return Ok(
                await _service
                .AssignULD(
                    request));
        }

        [HttpGet(
        "{flightId}")]

        public async Task<IActionResult>
        Balance(
        int flightId)
        {
            return Ok(
                await _service
                .CalculateBalance(
                    flightId));
        }
    }
}