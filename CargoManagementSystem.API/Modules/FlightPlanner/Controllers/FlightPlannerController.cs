using CargoManagementSystem.API.Modules.FlightPlanner.DTOs;
using CargoManagementSystem.API.Modules.FlightPlanner.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.FlightPlanner.Controllers
{
    [ApiController]
    [Route("api/flight-planner")]
    [Authorize]
    public class FlightPlannerController
        : ControllerBase
    {
        private readonly
        FlightPlannerService
        _service;

        public FlightPlannerController(
            FlightPlannerService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
            Roles =
            "Admin,FlightPlanner")]

        public async
        Task<IActionResult>
        Create(
        CreateFlightPlanDto request)
        {
            return Ok(
                await _service
                .CreatePlan(
                    request));
        }

        [HttpPost(
        "finalize/{planId}")]

        public async
        Task<IActionResult>
        Finalize(int planId)
        {
            return Ok(
                await _service
                .FinalizePlan(
                    planId));
        }
    }
}