using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.Dashboard.DTOs;
using CargoManagementSystem.API.Modules.Dashboard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.Dashboard.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _service;

        public DashboardController(DashboardService service)
        {
            _service = service;
        }

        /// <summary>GET /api/dashboard</summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<DashboardDto>>> Get()
        {
            var dashboard = await _service.GetDashboard();
            return Ok(ApiResponse<DashboardDto>.Ok(dashboard));
        }
    }
}
