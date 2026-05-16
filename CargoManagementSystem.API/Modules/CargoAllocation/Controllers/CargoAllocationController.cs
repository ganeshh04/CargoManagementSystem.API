using CargoManagementSystem.API
.Modules.CargoAllocation.DTOs;

using CargoManagementSystem.API
.Modules.CargoAllocation.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API
.Modules.CargoAllocation.Controllers
{
    [ApiController]
    [Route(
    "api/cargo-allocation")]

    [Authorize]

    public class
    CargoAllocationController
    : ControllerBase
    {
        private readonly
        CargoAllocationService
        _service;

        public
        CargoAllocationController(
            CargoAllocationService
            service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles =
        "Admin,FlightPlanner")]

        public async
        Task<IActionResult>
        Allocate(
        AllocateCargoDto request)
        {
            return Ok(
                await
                _service.Allocate(
                    request));
        }
    }
}