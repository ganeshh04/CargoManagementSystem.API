using CargoManagementSystem.API.Modules.AircraftMaster.DTOs;
using CargoManagementSystem.API.Modules.AircraftMaster.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.AircraftMaster.Controllers
{
    [ApiController]
    [Route("api/aircraft")]
    [Authorize]
    public class AircraftController
        : ControllerBase
    {
        private readonly
        AircraftService
        _service;

        public AircraftController(
            AircraftService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles = "Admin")]
        public async Task<IActionResult>
        Create(
        CreateAircraftDto request)
        {
            return Ok(
            await _service
            .Create(request));
        }

        [HttpGet]
        public async Task<IActionResult>
        Get()
        {
            return Ok(
            await _service
            .GetAll());
        }
    }
}