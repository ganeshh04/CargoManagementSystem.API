using CargoManagementSystem.API.Common.Mediator;
using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Common.Results;
using CargoManagementSystem.API.Common.Services;
using CargoManagementSystem.API.Modules.Bookings.Commands;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Handlers;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;


namespace CargoManagementSystem.API.Modules.Bookings.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly BookingService _service;
        private readonly IdempotencyService _idempotencyService;
        private readonly BookingCommandService _commandService;
        private readonly IMediator _mediator;

        public BookingController(BookingService service, IdempotencyService idempotencyService, BookingCommandService commandService, IMediator mediator)
        {
            _service = service;
            _idempotencyService = idempotencyService;
            _commandService = commandService;
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<ApiResponse<PagedResult<Booking>>>> GetBookings(
                [FromQuery] int page = 1,
                [FromQuery] int pageSize = 20,
                [FromQuery] string? status = null,
                [FromQuery] string? search = null)
        {
            // Guard against abuse — someone passing pageSize=100000
            if (pageSize > 100) pageSize = 100;
            if (page < 1) page = 1;

            var result = await _service.GetBookings(page, pageSize, status, search);

            return Ok(ApiResponse<PagedResult<Booking>>.Ok(result,
                $"{result.TotalCount} bookings found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────



        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<BookingResponseDto>>> GetById(
    int id,
    [FromHeader(Name = "If-None-Match")] string? ifNoneMatch)
        {
            var booking = await _service.GetById(id);

            var etag = $"\"{booking.RowVersion}\"";

            if (!string.IsNullOrEmpty(ifNoneMatch) && ifNoneMatch == etag)
            {
                return StatusCode(StatusCodes.Status304NotModified);
            }

            Response.Headers.ETag = etag;

            return Ok(ApiResponse<BookingResponseDto>.Ok(
                BookingResponseDto.From(booking)));
        }
        // ── GET BY AWB ────────────────────────────────────────────

        [HttpGet("awb/{awbNumber}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<BookingResponseDto>>> GetByAWB(string awbNumber)
        {
            var booking = await _service.GetByAWBNumber(awbNumber);
            return Ok(ApiResponse<BookingResponseDto>.Ok(
                BookingResponseDto.From(booking)));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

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

        
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ApiResponse<Booking>>> CreateBooking(
     [FromBody] CreateBookingDto dto,
     [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey)
        {
            string? requestHash = null;

            // Check for duplicate request
            if (!string.IsNullOrWhiteSpace(idempotencyKey))
            {
                requestHash = _idempotencyService.ComputeHash(dto);
                var existing = await _idempotencyService.GetExistingRecord(idempotencyKey);

                if (existing != null)
                {
                    // Same key, different payload — don't replay, flag it
                    if (existing.RequestHash != requestHash)
                    {
                        return Conflict(ApiResponse<Booking>.Fail(
                            new List<string> { "Idempotency-Key was already used with a different request." }));
                    }

                    // Return the stored response — don't create again
                    var cachedResponse = System.Text.Json.JsonSerializer
                        .Deserialize<ApiResponse<Booking>>(existing.Response);
                    return StatusCode(existing.StatusCode, cachedResponse);
                }
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _service.CreateBooking(dto, userId);

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<Booking>.Fail(result.Errors));

            var response = ApiResponse<Booking>.Ok(
                result.Value!,
                $"Booking {result.Value!.AWBNumber} created successfully.");

            // Save the response for future duplicate requests
            if (!string.IsNullOrWhiteSpace(idempotencyKey))
                await _idempotencyService.SaveRecord(idempotencyKey, requestHash!, response, 200);

            return Ok(response);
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
            var result = await _service.UpdateStatus(id, dto.BookingStatus);

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<BookingResponseDto>.Fail(result.Errors));

            return Ok(ApiResponse<BookingResponseDto>.Ok(
                BookingResponseDto.From(result.Value!),
                $"Status updated to {dto.BookingStatus}."));
        }
        // ── ASSIGN TO FLIGHT ──────────────────────────────────────

        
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

        //[HttpDelete("{id:int}/cancel")]
        //public async Task<ActionResult<ApiResponse<object>>> Cancel(int id)
        //{
        //    var message = await _service.Cancel(id);
        //    return Ok(ApiResponse<object>.Ok(null, message));
        //}

        ///// <summary>DELETE /api/bookings/{id}/cancel</summary>
        //[HttpDelete("{id:int}/cancel")]
        //public async Task<ActionResult<ApiResponse<object>>> Cancel(int id)
        //{
        //    var message = await _commandService.CancelAsync(id, GetUserId());
        //    return Ok(ApiResponse<object>.Ok(null, message));
        //}


        [HttpDelete("{id:int}/cancel")]
        public async Task<ActionResult<ApiResponse<object>>> Cancel(int id)
        {
            var message = await _mediator.SendAsync(new CancelBookingRequest(id, GetUserId()));
            return Ok(ApiResponse<object>.Ok(null, message));
        }
        /// <summary>POST /api/bookings/{id}/undo-cancel (within 15 minutes)</summary>
        //[HttpPost("{id:int}/undo-cancel")]
        //[Authorize(Roles = "Admin,Manager")]
        //public async Task<ActionResult<ApiResponse<object>>> UndoCancel(int id)
        //{
        //    var message = await _commandService.UndoCancelAsync(id, GetUserId());
        //    return Ok(ApiResponse<object>.Ok(null, message));
        //}

        [HttpPost("{id:int}/undo-cancel")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> UndoCancel(int id)
        {
            var message = await _mediator.SendAsync(new UndoCancelBookingRequest(id, GetUserId()));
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
