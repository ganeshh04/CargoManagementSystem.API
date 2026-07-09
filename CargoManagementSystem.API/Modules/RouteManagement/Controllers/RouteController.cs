using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.RouteManagement.DTOs;
using CargoManagementSystem.API.Modules.RouteManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.RouteManagement.Controllers
{
    [ApiController]
    [Route("api/routes")]
    [Authorize]
    public class RouteController : ControllerBase
    {
        private readonly RouteService _service;

        public RouteController(RouteService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/routes
        /// Optional: ?isActive=true
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<List<RouteResponseDto>>>> GetAll(
            [FromQuery] bool? isActive)
        {
            var routes = await _service.GetAll(isActive);
            var dtos = routes.Select(RouteResponseDto.From).ToList();

            return Ok(ApiResponse<List<RouteResponseDto>>.Ok(
                dtos, $"{dtos.Count} routes found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/routes/{id}</summary>
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<RouteResponseDto>>> GetById(int id)
        {
            var route = await _service.GetById(id);
            return Ok(ApiResponse<RouteResponseDto>.Ok(
                RouteResponseDto.From(route)));
        }

        // ── SEARCH ────────────────────────────────────────────────

        /// <summary>
        /// GET /api/routes/search?origin=KUL&destination=LHR
        /// Find all routes between two airports (including via transits)
        /// </summary>
        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<List<RouteResponseDto>>>> Search(
            [FromQuery] string origin = "",
            [FromQuery] string destination = "")
        {
            var routes = await _service.Search(origin, destination);
            var dtos = routes.Select(RouteResponseDto.From).ToList();

            return Ok(ApiResponse<List<RouteResponseDto>>.Ok(
                dtos, $"{dtos.Count} routes found."));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/routes/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<RouteSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<RouteSummaryDto>.Ok(summary));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/routes</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<RouteResponseDto>>> Create(
            [FromBody] CreateRouteDto dto)
        {
            var route = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = route.Id },
                ApiResponse<RouteResponseDto>.Ok(
                    RouteResponseDto.From(route),
                    $"Route {route.FlightPath} created successfully."));
        }

        // ── UPDATE ────────────────────────────────────────────────

        /// <summary>PUT /api/routes/{id}</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<RouteResponseDto>>> Update(
            int id,
            [FromBody] UpdateRouteDto dto)
        {
            var route = await _service.Update(id, dto);
            return Ok(ApiResponse<RouteResponseDto>.Ok(
                RouteResponseDto.From(route),
                "Route updated successfully."));
        }

        // ── DEACTIVATE ────────────────────────────────────────────

        /// <summary>DELETE /api/routes/{id}</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> Deactivate(int id)
        {
            var message = await _service.Deactivate(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── REACTIVATE ────────────────────────────────────────────

        /// <summary>PATCH /api/routes/{id}/reactivate</summary>
        [HttpPatch("{id:int}/reactivate")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> Reactivate(int id)
        {
            var message = await _service.Reactivate(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }
    }
}
