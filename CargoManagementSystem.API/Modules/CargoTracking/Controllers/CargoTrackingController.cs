using CargoManagementSystem.API.Modules.CargoTracking.DTOs;
using CargoManagementSystem.API.Modules.CargoTracking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.CargoTracking.Controllers
{
    [ApiController]
    [Route("api/tracking")]
    [Authorize]
    public class CargoTrackingController
        : ControllerBase
    {
        private readonly
        CargoTrackingService
        _service;

        public CargoTrackingController(
            CargoTrackingService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles =
        "Admin,WarehouseStaff")]
        public async Task<IActionResult>
        Update(
        TrackingUpdateDto request)
        {
            return Ok(
            await _service
            .UpdateTracking(
                request));
        }

        [HttpGet("{bookingId}")]
        public async Task<IActionResult>
        Timeline(int bookingId)
        {
            return Ok(
                await _service
                .GetTracking(
                    bookingId));
        }
    }
}