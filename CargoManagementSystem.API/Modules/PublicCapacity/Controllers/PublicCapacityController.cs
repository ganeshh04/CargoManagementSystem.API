using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.PublicCapacity.DTOs;
using CargoManagementSystem.API.Modules.PublicCapacity.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CargoManagementSystem.API.Modules.PublicCapacity.Controllers
{
    [ApiController]
    [Route("api/public/capacity")]
    [EnableRateLimiting("PublicApiPolicy")]
    public class PublicCapacityController : ControllerBase
    {
        private readonly PublicCapacityService _service;

        public PublicCapacityController(PublicCapacityService service)
        {
            _service = service;
        }

        /// <summary>
        /// GET /api/public/capacity
        /// Public, no login required. Returns upcoming flights with a
        /// simple availability badge. Cached server-side for 30 seconds —
        /// every visitor in that window gets the same cached result,
        /// so a busy homepage doesn't hammer the database.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<PublicCapacityResponseDto>>> GetCapacity()
        {
            var snapshot = await _service.GetCapacitySnapshot();
            return Ok(ApiResponse<PublicCapacityResponseDto>.Ok(snapshot));
        }
    }
}
