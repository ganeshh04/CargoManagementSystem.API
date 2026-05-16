using CargoManagementSystem.API.Modules.FlightManagement.DTOs;
using CargoManagementSystem.API.Modules.FlightManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.FlightManagement.Controllers
{
    [Route("api/aircrafts")]
    [ApiController]
    [Authorize]
    public class AircraftController : ControllerBase
    {
        private readonly AircraftService
            _aircraftService;

        public AircraftController(
            AircraftService aircraftService)
        {
            _aircraftService =
                aircraftService;
        }

        [HttpPost]

        [Authorize(
            Roles = "Admin")]
        public async Task<IActionResult>
        Create(CreateAircraftDto request)
        {
            return Ok(
                await _aircraftService
                .CreateAircraft(request));
        }

        [HttpGet]
        public async Task<IActionResult>
        Get()
        {
            return Ok(
                await _aircraftService
                .GetAll());
        }
    }
}