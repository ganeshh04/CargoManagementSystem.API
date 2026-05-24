
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.DTOs;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules
.AircraftLoadingZoneManagement.Controllers
{
    [ApiController]
    [Route(
    "api/loading-zones")]
    [Authorize]
    public class
    AircraftLoadingZoneController
    : ControllerBase
    {
        private readonly
        AircraftLoadingZoneService
        _service;

        public
        AircraftLoadingZoneController(
        AircraftLoadingZoneService
        service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
Roles =
"FlightPlanner,Admin")]

        public async
Task<IActionResult>
Create(
CreateZoneDto request)
        {
            return Ok(
            await _service
            .CreateZone(request));
        }

        [HttpPost(
        "assign")]

        [Authorize(
        Roles =
        "FlightPlanner")]

        public async
        Task<IActionResult>
        Assign(
        AssignZoneDto request)
        {
            return Ok(
            await _service
            .Assign(request));
        }
    }
}