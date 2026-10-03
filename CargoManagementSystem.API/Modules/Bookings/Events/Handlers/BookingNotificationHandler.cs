using CargoManagementSystem.API.Common.Events;
using CargoManagementSystem.API.Modules.Bookings.Events;
using CargoManagementSystem.API.Modules.Notifications.DTOs;
using CargoManagementSystem.API.Modules.Notifications.Models;
using CargoManagementSystem.API.Modules.Notifications.Services;

namespace CargoManagementSystem.API.Modules.Bookings.Events.Handlers
{
    public class BookingNotificationHandler : IDomainEventHandler<BookingCreatedEvent>
    {
        private readonly NotificationService _notificationService;

        public BookingNotificationHandler(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task HandleAsync(BookingCreatedEvent domainEvent)
        {
            foreach (var role in new[] { "Admin", "Manager" })
            {
                await _notificationService.Broadcast(new BroadcastNotificationDto
                {
                    Title = $"New Booking — {domainEvent.AWBNumber}",
                    Message = $"{domainEvent.CustomerName} | {domainEvent.Origin}→{domainEvent.Destination} | {domainEvent.Weight}kg",
                    Type = NotificationType.BookingUpdate,
                    Role = role
                });
            }
        }
    }
}