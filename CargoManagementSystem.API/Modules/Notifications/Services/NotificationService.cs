using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Notifications.DTOs;
using CargoManagementSystem.API.Modules.Notifications.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Notifications.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _context;

        public NotificationService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<string>
        Send(CreateNotificationDto request)
        {
            var notification =
                new Notification
                {
                    UserId =
                    request.UserId,

                    Title =
                    request.Title,

                    Message =
                    request.Message,

                    IsRead = false
                };

            _context.Notifications
                .Add(notification);

            await _context
                .SaveChangesAsync();

            return "Notification Sent";
        }

        public async Task<List<Notification>>
        GetUserNotifications(
            int userId)
        {
            return await _context
                .Notifications
                .Where(
                x => x.UserId ==
                userId)

                .OrderByDescending(
                x => x.CreatedDate)

                .ToListAsync();
        }

        public async Task<string>
        MarkAsRead(int id)
        {
            var notification =
                await _context
                .Notifications
                .FirstOrDefaultAsync(
                x => x.Id == id);

            if (notification == null)
                return "Not found";

            notification.IsRead = true;

            await _context
                .SaveChangesAsync();

            return "Marked as read";
        }
    }
}