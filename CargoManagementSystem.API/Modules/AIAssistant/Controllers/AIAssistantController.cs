using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.AIAssistant.DTOs;
using CargoManagementSystem.API.Modules.AIAssistant.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.AIAssistant.Controllers
{
    [Route("api/public/assistant")]
    [ApiController]
    public class AIAssistantController : ControllerBase
    {
        public readonly AIAssistantService _service;

        public AIAssistantController(AIAssistantService service)
        {
            _service = service;

        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AIAssistantResponseDto>>> Ask(
            [FromBody] AIAssistantRequestDto dto)
        {
            
                var result = await _service.Ask(dto);
                return Ok(ApiResponse<AIAssistantResponseDto>.Ok(result));
            
        }
    }
}
