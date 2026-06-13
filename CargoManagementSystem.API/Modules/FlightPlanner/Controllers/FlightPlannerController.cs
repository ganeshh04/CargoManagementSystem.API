using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.FlightPlanner.DTOs;
using CargoManagementSystem.API.Modules.FlightPlanner.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.FlightPlanner.Controllers
{
    [ApiController]
    [Route("api/flight-planner")]
    [Authorize]
    public class FlightPlannerController : ControllerBase
    {
        private readonly FlightPlannerService _service;

        public FlightPlannerController(FlightPlannerService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/flight-planner
        /// Optional: ?isFinalized=false
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<FlightPlanResponseDto>>>> GetAll(
            [FromQuery] bool? isFinalized)
        {
            var plans = await _service.GetAll(isFinalized);
            var dtos = plans.Select(FlightPlanResponseDto.From).ToList();

            return Ok(ApiResponse<List<FlightPlanResponseDto>>.Ok(
                dtos, $"{dtos.Count} flight plans found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/flight-planner/{id}</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<FlightPlanResponseDto>>> GetById(int id)
        {
            var plan = await _service.GetById(id);
            return Ok(ApiResponse<FlightPlanResponseDto>.Ok(
                FlightPlanResponseDto.From(plan)));
        }

        // ── GET BY FLIGHT ─────────────────────────────────────────

        /// <summary>GET /api/flight-planner/flight/{flightId}</summary>
        [HttpGet("flight/{flightId:int}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<FlightPlanResponseDto>>> GetByFlight(
            int flightId)
        {
            var plan = await _service.GetByFlight(flightId);
            return Ok(ApiResponse<FlightPlanResponseDto>.Ok(
                FlightPlanResponseDto.From(plan)));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>
        /// POST /api/flight-planner
        /// Body: { "flightId": 1, "alternateAirport": "DXB", "remarks": "..." }
        /// Auto-calculates weight, zones, balance check
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<FlightPlanResponseDto>>> Create(
            [FromBody] CreateFlightPlanDto dto)
        {
            var plan = await _service.CreatePlan(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = plan.Id },
                ApiResponse<FlightPlanResponseDto>.Ok(
                    FlightPlanResponseDto.From(plan),
                    plan.IsBalanced
                        ? $"Flight plan created. Weight balanced across {plan.TotalBookings} bookings."
                        : $"Flight plan created. WARNING: Weight imbalanced — redistribute cargo."));
        }

        // ── FINALIZE ──────────────────────────────────────────────

        /// <summary>
        /// POST /api/flight-planner/finalize/{planId}
        /// Finalizes plan and transitions flight to Boarding
        /// </summary>
        [HttpPost("finalize/{planId:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<FlightPlanResponseDto>>> Finalize(
            int planId,
            [FromBody] FinalizePlanDto? dto = null)
        {
            var plan = await _service.FinalizePlan(planId, dto?.Remarks);

            return Ok(ApiResponse<FlightPlanResponseDto>.Ok(
                FlightPlanResponseDto.From(plan),
                $"Flight Plan finalized. Flight {plan.Flight?.FlightNumber} → Boarding."));
        }
    }
}
