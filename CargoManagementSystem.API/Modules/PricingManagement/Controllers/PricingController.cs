using CargoManagementSystem.API.Modules.PricingManagement.DTOs;
using CargoManagementSystem.API.Modules.PricingManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.PricingManagement.Controllers
{
    [ApiController]
    [Route("api/pricing")]
    [Authorize]
    public class PricingController
        : ControllerBase
    {
        private readonly
        PricingService
        _service;

        public PricingController(
            PricingService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles =
        "Admin,Agent")]
        public async
        Task<IActionResult>
        Calculate(
        PricingDto request)
        {
            return Ok(
            await _service
            .Calculate(request));
        }
    }
}