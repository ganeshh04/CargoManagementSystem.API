using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Services;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CargoManagementSystem.API.Modules.Bookings.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly BookingService
            _bookingService;

        public BookingController(
            BookingService bookingService)
        {
            _bookingService =
                bookingService;
        }

        [HttpPost]
        public async Task<IActionResult>
            Create(CreateBookingDto request)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(
                ClaimTypes.NameIdentifier));

            var result =
                await _bookingService
                .CreateBooking(
                    request,
                    userId);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult>
            GetAll()
        {
            return Ok(
                await _bookingService
                .GetAll());
        }
    }
}