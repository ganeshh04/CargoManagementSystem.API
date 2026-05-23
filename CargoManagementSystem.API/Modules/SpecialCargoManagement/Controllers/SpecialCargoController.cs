using CargoManagementSystem.API.Modules.SpecialCargoManagement.DTOs;
using CargoManagementSystem.API.Modules.SpecialCargoManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.SpecialCargoManagement.Controllers
{
    [ApiController]
    [Route(
    "api/special-cargo")]

    [Authorize]

    public class
    SpecialCargoController
    : ControllerBase
    {
        private readonly
        SpecialCargoService
        _service;

        public SpecialCargoController(
            SpecialCargoService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles =
        "Admin,WarehouseStaff")]

        public async
        Task<IActionResult>
        Create(
        SpecialCargoDto request)
        {
            return Ok(
            await _service
            .Create(request));
        }

        [HttpGet]
        public async
        Task<IActionResult>
        Get()
        {
            return Ok(
            await _service
            .GetAll());
        }
    }
}