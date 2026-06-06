using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.Services;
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
        private readonly BookingService _service;

        public BookingController(BookingService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/bookings
        /// Optional filters: ?status=Pending&flightId=1&customerId=2&from=2024-01-01&to=2024-12-31
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<BookingResponseDto>>>> GetAll(
            [FromQuery] BookingStatus? status,
            [FromQuery] int? flightId,
            [FromQuery] int? customerId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var bookings = await _service.GetAll(status, flightId, customerId, from, to);
            var dtos = bookings.Select(BookingResponseDto.From).ToList();

            return Ok(ApiResponse<List<BookingResponseDto>>.Ok(
                dtos, $"{dtos.Count} bookings found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/bookings/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<BookingResponseDto>>> GetById(int id)
        {
            var booking = await _service.GetById(id);
            return Ok(ApiResponse<BookingResponseDto>.Ok(
                BookingResponseDto.From(booking)));
        }

        // ── GET BY AWB ────────────────────────────────────────────

        /// <summary>GET /api/bookings/awb/{awbNumber} — track by AWB (public)</summary>
        [HttpGet("awb/{awbNumber}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<BookingResponseDto>>> GetByAWB(string awbNumber)
        {
            var booking = await _service.GetByAWBNumber(awbNumber);
            return Ok(ApiResponse<BookingResponseDto>.Ok(
                BookingResponseDto.From(booking)));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/bookings/summary — dashboard stats</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<BookingSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<BookingSummaryDto>.Ok(summary));
        }

        // ── GET BY CUSTOMER ───────────────────────────────────────

        /// <summary>GET /api/bookings/customer/{customerId}</summary>
        [HttpGet("customer/{customerId:int}")]
        public async Task<ActionResult<ApiResponse<List<BookingResponseDto>>>> GetByCustomer(int customerId)
        {
            var bookings = await _service.GetByCustomer(customerId);
            var dtos = bookings.Select(BookingResponseDto.From).ToList();
            return Ok(ApiResponse<List<BookingResponseDto>>.Ok(dtos));
        }

        // ── GET BY FLIGHT ─────────────────────────────────────────

        /// <summary>GET /api/bookings/flight/{flightId}</summary>
        [HttpGet("flight/{flightId:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<BookingResponseDto>>>> GetByFlight(int flightId)
        {
            var bookings = await _service.GetByFlight(flightId);
            var dtos = bookings.Select(BookingResponseDto.From).ToList();
            return Ok(ApiResponse<List<BookingResponseDto>>.Ok(dtos));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/bookings — create new booking</summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<BookingResponseDto>>> Create(
            [FromBody] CreateBookingDto dto)
        {
            var userId = GetUserId();
            var booking = await _service.CreateBooking(dto, userId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = booking.Id },
                ApiResponse<BookingResponseDto>.Ok(
                    BookingResponseDto.From(booking),
                    $"Booking {booking.AWBNumber} created successfully."));
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        /// <summary>
        /// PATCH /api/bookings/{id}/status
        /// Body: { "bookingStatus": "Confirmed" }
        /// </summary>
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<BookingResponseDto>>> UpdateStatus(
            int id,
            [FromBody] UpdateBookingDto dto)
        {
            var booking = await _service.UpdateStatus(id, dto.BookingStatus);
            return Ok(ApiResponse<BookingResponseDto>.Ok(
                BookingResponseDto.From(booking),
                $"Status updated to {dto.BookingStatus}."));
        }

        // ── ASSIGN TO FLIGHT ──────────────────────────────────────

        /// <summary>
        /// PATCH /api/bookings/{id}/assign-flight
        /// Body: { "flightId": 1, "uldId": 2 }
        /// </summary>
        [HttpPatch("{id:int}/assign-flight")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<BookingResponseDto>>> AssignFlight(
            int id,
            [FromBody] AssignFlightDto dto)
        {
            var booking = await _service.AssignToFlight(id, dto);
            return Ok(ApiResponse<BookingResponseDto>.Ok(
                BookingResponseDto.From(booking),
                $"Booking assigned to flight successfully."));
        }

        // ── CANCEL ────────────────────────────────────────────────

        /// <summary>DELETE /api/bookings/{id}/cancel</summary>
        [HttpDelete("{id:int}/cancel")]
        public async Task<ActionResult<ApiResponse<object>>> Cancel(int id)
        {
            var message = await _service.Cancel(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── HELPER ───────────────────────────────────────────────

        private int GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst("sub")?.Value;
            return int.TryParse(claim, out var id) ? id : 0;
        }
    }
}
