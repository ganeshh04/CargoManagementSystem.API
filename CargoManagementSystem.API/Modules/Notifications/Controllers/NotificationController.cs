using CargoManagementSystem.API.Modules.Notifications.DTOs;
using CargoManagementSystem.API.Modules.Notifications.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.Notifications.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationController
        : ControllerBase
    {
        private readonly
        NotificationService
        _service;

        public NotificationController(
            NotificationService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles = "Admin")]
        public async Task<IActionResult>
        Send(
        CreateNotificationDto request)
        {
            return Ok(
                await _service
                .Send(request));
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult>
        Get(int userId)
        {
            return Ok(
                await _service
                .GetUserNotifications(
                userId));
        }

        [HttpPut(
        "read/{id}")]
        public async Task<IActionResult>
        Read(int id)
        {
            return Ok(
                await _service
                .MarkAsRead(id));
        }
    }
}