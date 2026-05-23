using CargoManagementSystem.API.Modules.AirportMaster.DTOs;
using CargoManagementSystem.API.Modules.AirportMaster.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.AirportMaster.Controllers
{
    [ApiController]
    [Route("api/airports")]
    [Authorize]
    public class AirportController
        : ControllerBase
    {
        private readonly
        AirportService
        _service;

        public AirportController(
            AirportService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles = "Admin")]
        public async Task<IActionResult>
        Create(
        CreateAirportDto request)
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