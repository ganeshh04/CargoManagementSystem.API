using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Notifications.DTOs;
using CargoManagementSystem.API.Modules.Notifications.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Notifications.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            AppDbContext context,
            ILogger<NotificationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ── SEND TO SPECIFIC USER ─────────────────────────────────
        public async Task NotifyUser(
            int userId,
            string title,
            string message,
            NotificationType type = NotificationType.Info,
            string? link = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                Link = link,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Notification sent to user {UserId}: {Title}", userId, title);
        }

        // ── BROADCAST TO ROLE ─────────────────────────────────────
        public async Task<int> Broadcast(BroadcastNotificationDto dto)
        {
            // Get all active users matching the role (or all if no role specified)
            var query = _context.Users.Where(u => u.IsActive).AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Role) &&
                Enum.TryParse<Authentication.Models.Role>(dto.Role, true, out var parsedRole))
            {
                query = query.Where(u => u.UserRole == parsedRole);
            }

            var userIds = await query.Select(u => u.Id).ToListAsync();

            if (!userIds.Any()) return 0;

            var notifications = userIds.Select(uid => new Notification
            {
                UserId = uid,
                Title = dto.Title,
                Message = dto.Message,
                Type = dto.Type,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            await _context.Notifications.AddRangeAsync(notifications);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Broadcast '{Title}' sent to {Count} users (role: {Role})",
                dto.Title, notifications.Count, dto.Role ?? "all");

            return notifications.Count;
        }

        // ── SEND (original method — kept for backward compatibility) ──
        public async Task<string> Send(CreateNotificationDto request)
        {
            await NotifyUser(
                request.UserId,
                request.Title,
                request.Message,
                request.Type,
                request.Link);

            return "Notification Sent";
        }

        // ── GET USER NOTIFICATIONS ────────────────────────────────
        public async Task<List<Notification>> GetUserNotifications(int userId)
        {
            return await _context.Notifications
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        // ── GET UNREAD COUNT ──────────────────────────────────────
        public async Task<int> GetUnreadCount(int userId)
        {
            return await _context.Notifications
                .CountAsync(x => x.UserId == userId && !x.IsRead);
        }

        // ── MARK AS READ ──────────────────────────────────────────
        public async Task<string> MarkAsRead(int id)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(x => x.Id == id);

            if (notification == null) return "Not found";

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return "Marked as read";
        }

        // ── MARK ALL READ ─────────────────────────────────────────
        public async Task<int> MarkAllRead(int userId)
        {
            var unread = await _context.Notifications
                .Where(x => x.UserId == userId && !x.IsRead)
                .ToListAsync();

            foreach (var n in unread)
            {
                n.IsRead = true;
                n.ReadAt = DateTime.UtcNow;
            }

            if (unread.Any())
                await _context.SaveChangesAsync();

            return unread.Count;
        }
    }
}