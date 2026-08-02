using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.PublicCapacity.DTOs;
using CargoManagementSystem.API.Modules.PublicCapacity.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CargoManagementSystem.API.Modules.PublicCapacity.Controllers
{
    [ApiController]
    [Route("api/public/quote")]
    [EnableRateLimiting("PublicApiPolicy")]
    public class PublicQuoteController : ControllerBase
    {
        private readonly PublicQuoteService _service;

        public PublicQuoteController(PublicQuoteService service)
        {
            _service = service;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<PublicQuoteResponseDto>>>GetQuote(
            [FromBody] PublicQuoteRequestDto dto)
            {
            var result = await _service.CalculateQuote(dto);
            return Ok(ApiResponse<PublicQuoteResponseDto>.Ok(result));
            }
    }
}
