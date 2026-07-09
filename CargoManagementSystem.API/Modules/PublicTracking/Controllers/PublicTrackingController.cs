using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.PublicTracking.DTOs;
using CargoManagementSystem.API.Modules.PublicTracking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.PublicTracking.Controllers
{
    [Route("api/public/tracking")]
    [ApiController]
    public class PublicTrackingController : ControllerBase
    {
        private readonly PublicTrackingService _service;

        public PublicTrackingController(PublicTrackingService service) 
        {
            _service = service;
        }

        [HttpGet("{awbNumber}")]

        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<PublicTrackingResponseDto>>> Get(string awbNumber)
        {
            var result = await _service.GetByAWB(awbNumber);

            return Ok(ApiResponse<PublicTrackingResponseDto>.Ok(result));
        }
}}
