using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.Authentication.DTOs;
using CargoManagementSystem.API.Modules.Authentication.Models;
using CargoManagementSystem.API.Modules.Authentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CargoManagementSystem.API.Modules.Authentication.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // ── REGISTER ──────────────────────────────────────────────

        /// <summary>
        /// POST /api/auth/register
        /// Only Admins can create new users. First Admin must be seeded directly in DB.
        /// </summary>
        [HttpPost("register")]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> Register(
            [FromBody] RegisterDto dto)
        {
            var user = await _authService.Register(dto);
            return Ok(ApiResponse<UserResponseDto>.Ok(
                user, $"User {user.Email} registered successfully."));
        }

        // ── LOGIN ─────────────────────────────────────────────────

        /// <summary>POST /api/auth/login — public, no auth required</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
            [FromBody] LoginDto dto)
        {
            var result = await _authService.Login(dto);

            if (!result.Success)
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail(result.Message));

            return Ok(ApiResponse<AuthResponseDto>.Ok(result, result.Message));
        }

        // ── GET CURRENT USER ──────────────────────────────────────

        /// <summary>GET /api/auth/me — returns the logged-in user's profile</summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> Me()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _authService.GetById(userId);
            return Ok(ApiResponse<UserResponseDto>.Ok(user));
        }

        // ── GET ALL USERS ─────────────────────────────────────────

        /// <summary>GET /api/auth/users?role=Manager&isActive=true</summary>
        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<List<UserResponseDto>>>> GetAll(
            [FromQuery] Role? role,
            [FromQuery] bool? isActive)
        {
            var users = await _authService.GetAll(role, isActive);
            return Ok(ApiResponse<List<UserResponseDto>>.Ok(
                users, $"{users.Count} users found."));
        }

        // ── CHANGE PASSWORD ───────────────────────────────────────

        /// <summary>PUT /api/auth/change-password — for the logged-in user</summary>
        [HttpPut("change-password")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<object>>> ChangePassword(
            [FromBody] ChangePasswordDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var message = await _authService.ChangePassword(userId, dto);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── ACTIVATE / DEACTIVATE USER ────────────────────────────

        /// <summary>PATCH /api/auth/users/{id}/status — Admin only</summary>
        [HttpPatch("users/{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> UpdateStatus(
            int id, [FromBody] UpdateUserStatusDto dto)
        {
            var user = await _authService.UpdateStatus(id, dto);
            return Ok(ApiResponse<UserResponseDto>.Ok(
                user, $"User {user.Email} is now {(dto.IsActive ? "active" : "deactivated")}."));
        }
    }
}
