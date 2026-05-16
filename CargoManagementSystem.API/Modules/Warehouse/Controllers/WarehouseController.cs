using CargoManagementSystem.API.Modules.Warehouse.DTOs;
using CargoManagementSystem.API.Modules.Warehouse.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.Warehouse.Controllers
{
    [ApiController]
    [Route("api/warehouse")]
    [Authorize]
    public class WarehouseController
        : ControllerBase
    {
        private readonly
        WarehouseService _service;

        public WarehouseController(
            WarehouseService service)
        {
            _service = service;
        }

        [HttpPost("checkin")]

        [Authorize(
        Roles =
        "WarehouseStaff")]
        public async Task<IActionResult>
        CheckIn(
        CargoCheckInDto request)
        {
            return Ok(
                await _service
                .CheckIn(request));
        }

        [HttpPost("scan/{bookingId}")]
        public async Task<IActionResult>
        Scan(int bookingId)
        {
            return Ok(
                await _service
                .Scan(bookingId));
        }

        [HttpPost("damage")]
        public async Task<IActionResult>
        Damage(
        DamageReportDto request)
        {
            return Ok(
                await _service
                .ReportDamage(request));
        }

        [HttpPost("release/{bookingId}")]
        public async Task<IActionResult>
        Release(int bookingId)
        {
            return Ok(
                await _service
                .Release(bookingId));
        }
    }
}