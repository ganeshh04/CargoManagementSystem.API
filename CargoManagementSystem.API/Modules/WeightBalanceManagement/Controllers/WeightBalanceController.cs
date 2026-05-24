using CargoManagementSystem.API.Modules.WeightBalanceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.WeightBalanceManagement.Controllers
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

        [HttpPost(
        "{flightId}")]

        [Authorize(
        Roles =
        "FlightPlanner")]

        public async Task<IActionResult>
        Generate(
        int flightId)
        {
            return Ok(
            await _service
            .GenerateLoadSheet(
            flightId));
        }
    }
}