using CargoManagementSystem.API.Modules.Authentication.DTOs;
using CargoManagementSystem.API.Modules.Authentication.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.Authentication.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(
            AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult>
        Register(RegisterDto request)
        {
            var result =
                await _authService.Register(request);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult>
        Login(LoginDto request)
        {
            var result =
                await _authService.Login(request);

            return Ok(result);
        }
    }
}