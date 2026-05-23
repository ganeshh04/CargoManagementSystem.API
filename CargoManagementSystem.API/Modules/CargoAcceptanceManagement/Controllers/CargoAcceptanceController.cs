using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.DTOs;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Controllers
{
    [ApiController]
    [Route("api/cargo-acceptance")]
    [Authorize]
    public class CargoAcceptanceController
        : ControllerBase
    {
        private readonly
        CargoAcceptanceService
        _service;

        public CargoAcceptanceController(
            CargoAcceptanceService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles =
        "WarehouseStaff,Admin")]
        public async Task<IActionResult>
        Accept(
        CargoAcceptanceDto request)
        {
            return Ok(
                await _service
                .Accept(request));
        }
    }
}