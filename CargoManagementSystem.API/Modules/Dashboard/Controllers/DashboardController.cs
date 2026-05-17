using CargoManagementSystem.API.Modules.Dashboard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.Dashboard.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController
        : ControllerBase
    {
        private readonly
        DashboardService
        _service;

        public DashboardController(
            DashboardService service)
        {
            _service = service;
        }

        [HttpGet]

        [Authorize(
        Roles =
        "Admin,Manager")]
        public async
        Task<IActionResult>
        Get()
        {
            return Ok(
            await _service
            .GetDashboard());
        }
    }
}