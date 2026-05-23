using CargoManagementSystem.API.Modules.RouteManagement.DTOs;
using CargoManagementSystem.API.Modules.RouteManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.RouteManagement.Controllers
{
    [ApiController]
    [Route("api/routes")]
    [Authorize]
    public class RouteController
        : ControllerBase
    {
        private readonly
        RouteService _service;

        public RouteController(
            RouteService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles = "Admin")]
        public async Task<IActionResult>
        Create(
        CreateRouteDto request)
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