using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.CargoAllocation.DTOs;
using CargoManagementSystem.API.Modules.CargoAllocation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.CargoAllocation.Controllers
{
    [ApiController]
    [Route("api/cargo-allocation")]
    [Authorize]
    public class CargoAllocationController : ControllerBase
    {
        private readonly CargoAllocationService _service;

        public CargoAllocationController(CargoAllocationService service)
        {
            _service = service;
        }

        // ── GET ALLOCATED ─────────────────────────────────────────

        /// <summary>
        /// GET /api/cargo-allocation
        /// Optional: ?flightId=1
        /// Returns all bookings assigned to flights
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<AllocationResponseDto>>>> GetAllocations(
            [FromQuery] int? flightId)
        {
            var allocations = await _service.GetAllocations(flightId);
            return Ok(ApiResponse<List<AllocationResponseDto>>.Ok(
                allocations, $"{allocations.Count} allocations found."));
        }

        // ── GET UNALLOCATED ───────────────────────────────────────

        /// <summary>
        /// GET /api/cargo-allocation/unallocated
        /// Returns confirmed bookings not yet assigned to a flight
        /// </summary>
        [HttpGet("unallocated")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<AllocationResponseDto>>>> GetUnallocated()
        {
            var bookings = await _service.GetUnallocated();
            return Ok(ApiResponse<List<AllocationResponseDto>>.Ok(
                bookings, $"{bookings.Count} unallocated bookings."));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/cargo-allocation/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<AllocationSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<AllocationSummaryDto>.Ok(summary));
        }

        // ── ALLOCATE ──────────────────────────────────────────────

        /// <summary>
        /// POST /api/cargo-allocation
        /// Body: { "bookingId": 1, "flightId": 2, "uldId": 3 }
        /// Assigns a booking to a flight and ULD
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<AllocationResponseDto>>> Allocate(
            [FromBody] AllocateCargoDto dto)
        {
            var result = await _service.Allocate(dto);

            return Ok(ApiResponse<AllocationResponseDto>.Ok(
                result,
                $"Booking {result.AWBNumber} allocated to " +
                $"Flight {result.FlightNumber} / ULD {result.ULDNumber}. " +
                $"Flight remaining: {result.FlightRemainingCapacity} kg, " +
                $"ULD remaining: {result.ULDRemainingCapacity} kg."));
        }

        // ── DEALLOCATE ────────────────────────────────────────────

        /// <summary>
        /// DELETE /api/cargo-allocation/deallocate
        /// Body: { "bookingId": 1, "reason": "Customer request" }
        /// Removes booking from flight and ULD, restores capacity
        /// </summary>
        [HttpDelete("deallocate")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> Deallocate(
            [FromBody] DeallocateCargoDto dto)
        {
            var message = await _service.Deallocate(dto);
            return Ok(ApiResponse<object>.Ok(null, message));
        }
    }
}
