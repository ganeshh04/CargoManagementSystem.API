using CargoManagementSystem.API.Modules
.ULDPositionAssignment.DTOs;

using CargoManagementSystem.API.Modules
.ULDPositionAssignment.Services;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CargoManagementSystem.API.Modules
.ULDPositionAssignment.Controllers
{
    [ApiController]

    [Route(
    "api/uld-position")]

    [Authorize]

    public class
    ULDPositionController
    : ControllerBase
    {
        private readonly
        ULDPositionService
        _service;

        public
        ULDPositionController(
        ULDPositionService
        service)
        {
            _service = service;
        }

        [HttpPost(
        "assign")]

        [Authorize(
        Roles =
        "FlightPlanner")]

        public async
        Task<IActionResult>
        Assign(
        AssignULDPositionDto
        request)
        {
            return Ok(
            await _service
            .Assign(request));
        }
    }
}