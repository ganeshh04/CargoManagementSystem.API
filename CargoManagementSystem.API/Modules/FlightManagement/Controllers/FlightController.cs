using CargoManagementSystem.API.Modules.FlightManagement.DTOs;
using CargoManagementSystem.API.Modules.FlightManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.FlightManagement.Controllers
{
    [Route("api/flights")]
    [ApiController]
    [Authorize]
    public class FlightController : ControllerBase
    {
        private readonly FlightService
            _flightService;

        public FlightController(
            FlightService flightService)
        {
            _flightService =
                flightService;
        }

        [HttpPost]

        [Authorize(
            Roles = "Admin,FlightPlanner")]

        public async Task<IActionResult>
        Create(CreateFlightDto request)
        {
            return Ok(
                await _flightService
                .CreateFlight(request));
        }

        [HttpGet]

        public async Task<IActionResult>
        Get()
        {
            return Ok(
                await _flightService
                .GetFlights());
        }
    }
}