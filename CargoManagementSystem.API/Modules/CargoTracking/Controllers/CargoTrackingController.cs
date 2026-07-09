using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.CargoTracking.DTOs;
using CargoManagementSystem.API.Modules.CargoTracking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.CargoTracking.Controllers
{
    [ApiController]
    [Route("api/tracking")]
    public class CargoTrackingController : ControllerBase
    {
        private readonly CargoTrackingService _service;

        public CargoTrackingController(CargoTrackingService service)
        {
            _service = service;
        }

        // ── GET TIMELINE BY BOOKING ID ────────────────────────────

        /// <summary>GET /api/tracking/{bookingId} — get full timeline</summary>
        [HttpGet("{bookingId:int}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<TrackingTimelineDto>>> GetTimeline(
            int bookingId)
        {
            var timeline = await _service.GetTracking(bookingId);
            return Ok(ApiResponse<TrackingTimelineDto>.Ok(timeline));
        }

        // ── GET TIMELINE BY AWB (PUBLIC) ──────────────────────────

        /// <summary>
        /// GET /api/tracking/awb/{awbNumber}
        /// Public endpoint — no login required (for customer self-tracking)
        /// </summary>
        [HttpGet("awb/{awbNumber}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<TrackingTimelineDto>>> GetByAWB(
            string awbNumber)
        {
            var timeline = await _service.GetTrackingByAWB(awbNumber);
            return Ok(ApiResponse<TrackingTimelineDto>.Ok(timeline));
        }

        // ── UPDATE TRACKING ───────────────────────────────────────

        /// <summary>
        /// POST /api/tracking
        /// Body: { "bookingId": 1, "status": "InTransit", "location": "KUL Cargo Terminal", "remarks": "..." }
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<TrackingEventDto>>> Update(
            [FromBody] TrackingUpdateDto dto)
        {
            var tracking = await _service.UpdateTracking(dto);

            return Ok(ApiResponse<TrackingEventDto>.Ok(
                tracking,
                $"Tracking updated: {tracking.Status} at {tracking.Location}."));
        }
    }
}
