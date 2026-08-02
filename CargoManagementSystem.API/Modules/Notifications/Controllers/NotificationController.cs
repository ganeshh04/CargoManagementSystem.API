using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.Notifications.DTOs;
using CargoManagementSystem.API.Modules.Notifications.Models;
using CargoManagementSystem.API.Modules.Notifications.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CargoManagementSystem.API.Modules.Notifications.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationService _service;

        public NotificationController(NotificationService service)
        {
            _service = service;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/notifications/my
        [HttpGet("my")]
        public async Task<ActionResult<ApiResponse<List<Notification>>>> GetMy()
        {
            var notifications = await _service.GetUserNotifications(CurrentUserId);
            return Ok(ApiResponse<List<Notification>>.Ok(notifications));
        }

        // GET /api/notifications/my/unread-count
        [HttpGet("my/unread-count")]
        public async Task<ActionResult<ApiResponse<int>>> UnreadCount()
        {
            var count = await _service.GetUnreadCount(CurrentUserId);
            return Ok(ApiResponse<int>.Ok(count));
        }

        // PUT /api/notifications/{id}/read
        [HttpPut("{id:int}/read")]
        public async Task<ActionResult<ApiResponse<string>>> MarkRead(int id)
        {
            var result = await _service.MarkAsRead(id);
            return Ok(ApiResponse<string>.Ok(result));
        }

        // PUT /api/notifications/read-all
        [HttpPut("read-all")]
        public async Task<ActionResult<ApiResponse<object>>> MarkAllRead()
        {
            var count = await _service.MarkAllRead(CurrentUserId);
            return Ok(ApiResponse<object>.Ok(null, $"{count} notifications marked as read."));
        }

        // POST /api/notifications (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<string>>> Send(
            [FromBody] CreateNotificationDto request)
        {
            var result = await _service.Send(request);
            return Ok(ApiResponse<string>.Ok(result));
        }

        // POST /api/notifications/broadcast (Admin only)
        [HttpPost("broadcast")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> Broadcast(
            [FromBody] BroadcastNotificationDto dto)
        {
            var count = await _service.Broadcast(dto);
            return Ok(ApiResponse<object>.Ok(null,
                $"Notification broadcast to {count} users."));
        }
    }
}