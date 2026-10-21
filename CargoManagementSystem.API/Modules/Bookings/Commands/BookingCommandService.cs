using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.Repository;
using CargoManagementSystem.API.Modules.Notifications.DTOs;
using CargoManagementSystem.API.Modules.Notifications.Models;
using CargoManagementSystem.API.Modules.Notifications.Services;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Bookings.Commands
{
    public class BookingCommandService
    {
        private const string CancelCommandName = "CancelBooking";
        private static readonly TimeSpan UndoWindow = TimeSpan.FromMinutes(15);

        private readonly AppDbContext _context;
        private readonly IBookingRepository _repo;
        private readonly NotificationService _notificationService;
        private readonly ILogger<BookingCommandService> _logger;

        public BookingCommandService(
            AppDbContext context,
            IBookingRepository repo,
            NotificationService notificationService,
            ILogger<BookingCommandService> logger)
        {
            _context = context;
            _repo = repo;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task<string> CancelAsync(int bookingId, int userId)
        {
            var command = new CancelBookingCommand(bookingId, _context, _repo);
            await command.ExecuteAsync();

            // The log joins the SAME SaveChanges as the booking and flight changes:
            // one transaction, so no cancellation can exist without its undo record.
            _context.BookingCommandLogs.Add(new BookingCommandLog
            {
                BookingId = bookingId,
                CommandType = CancelCommandName,
                PreviousStatus = command.PreviousStatus,
                FlightId = command.FlightId,
                WeightRestored = command.WeightRestored,
                ExecutedByUserId = userId,
                ExecutedAt = DateTime.UtcNow
            });

            await SaveAsync();

            var booking = command.TargetBooking!;
            _logger.LogInformation("Booking {AWB} cancelled by User {UserId}", booking.AWBNumber, userId);

            await NotifyManagersAsync(
                $"Booking Cancelled — {booking.AWBNumber}",
                $"{booking.CustomerName} | {booking.Origin}→{booking.Destination}",
                NotificationType.Alert);

            return $"Booking {booking.AWBNumber} cancelled successfully.";
        }

        public async Task<string> UndoCancelAsync(int bookingId, int userId)
        {
            var log = await _context.BookingCommandLogs
                .Where(l => l.BookingId == bookingId
                         && l.CommandType == CancelCommandName
                         && l.UndoneAt == null)
                .OrderByDescending(l => l.ExecutedAt)
                .FirstOrDefaultAsync()
                ?? throw new NotFoundException(
                    $"No undoable cancellation found for Booking #{bookingId}.");

            if (DateTime.UtcNow - log.ExecutedAt > UndoWindow)
                throw new BusinessException(
                    $"The undo window ({UndoWindow.TotalMinutes:0} minutes) has passed.");

            var command = new CancelBookingCommand(bookingId, _context, _repo);
            command.LoadState(log);
            await command.UndoAsync();

            log.UndoneAt = DateTime.UtcNow;
            log.UndoneByUserId = userId;

            await SaveAsync();

            var booking = command.TargetBooking!;
            _logger.LogInformation("Cancellation of {AWB} undone by User {UserId}", booking.AWBNumber, userId);

            await NotifyManagersAsync(
                $"Cancellation Undone — {booking.AWBNumber}",
                $"{booking.CustomerName} restored to {booking.BookingStatus}",
                NotificationType.BookingUpdate);

            return $"Cancellation of booking {booking.AWBNumber} undone. Status restored to {booking.BookingStatus}.";
        }

        // Goes through the repository so the Decorator's cache invalidation runs
        private async Task SaveAsync()
        {
            try
            {
                await _repo.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException(
                    "This booking was modified by another user. Please refresh and try again.");
            }
        }

        private async Task NotifyManagersAsync(string title, string message, NotificationType type)
        {
            try
            {
                await _notificationService.Broadcast(new BroadcastNotificationDto
                {
                    Title = title,
                    Message = message,
                    Type = type,
                    Role = "Manager"
                });
            }
            catch (Exception ex)
            {
                // The booking change already committed; a failed notification must not fail it
                _logger.LogWarning("Failed to send notification: {Error}", ex.Message);
            }
        }
    }
}