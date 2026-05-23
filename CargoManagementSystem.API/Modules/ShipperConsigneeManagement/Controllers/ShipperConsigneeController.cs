using CargoManagementSystem.API.Modules
.ShipperConsigneeManagement.DTOs;

using CargoManagementSystem.API.Modules
.ShipperConsigneeManagement.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules
.ShipperConsigneeManagement.Controllers
{
    [ApiController]
    [Route(
    "api/shippers")]

    [Authorize]
    public class
    ShipperConsigneeController
    : ControllerBase
    {
        private readonly
        ShipperConsigneeService
        _service;

        public
        ShipperConsigneeController(
        ShipperConsigneeService
        service)
        {
            _service = service;
        }

        [HttpPost]

        public async
        Task<IActionResult>
        Create(
        CreateShipperConsigneeDto
        request)
        {
            return Ok(
            await _service
            .Create(request));
        }

        [HttpGet(
        "{bookingId}")]
        public async
        Task<IActionResult>
        Get(
        int bookingId)
        {
            return Ok(
            await _service
            .GetByBooking(
            bookingId));
        }
    }
}