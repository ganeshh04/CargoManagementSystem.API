using CargoManagementSystem.API.Modules.ULDManagement.DTOs;
using CargoManagementSystem.API.Modules.ULDManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.ULDManagement.Controllers
{
    [ApiController]
    [Route("api/ulds")]
    [Authorize]
    public class ULDController : ControllerBase
    {
        private readonly ULDService
            _service;

        public ULDController(
            ULDService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
            Roles =
            "Admin,WarehouseStaff")]
        public async Task<IActionResult>
        Create(CreateULDDto request)
        {
            return Ok(
                await _service.Create(
                    request));
        }

        [HttpPost("allocate")]
        public async Task<IActionResult>
        Allocate(
            AllocateBookingToULDDto request)
        {
            return Ok(
                await _service
                .AllocateCargo(
                    request));
        }
    }
}