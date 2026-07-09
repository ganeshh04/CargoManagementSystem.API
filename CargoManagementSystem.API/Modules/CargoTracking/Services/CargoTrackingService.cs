using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.CargoTracking.DTOs;
using CargoManagementSystem.API.Modules.CargoTracking.Models;
using CargoManagementSystem.API.Modules.CargoTracking.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.CargoTracking.Services
{
    public class CargoTrackingService
    {
        private readonly ICargoTrackingRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<CargoTrackingService> _logger;

        public CargoTrackingService(
            ICargoTrackingRepository repo,
            AppDbContext context,
            ILogger<CargoTrackingService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── UPDATE TRACKING ───────────────────────────────────────

        public async Task<TrackingEventDto> UpdateTracking(TrackingUpdateDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.Location))
                errors.Add("Location is required.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Validate booking
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            if (booking.BookingStatus == BookingStatus.Cancelled)
                throw new BusinessException(
                    "Cannot update tracking for a cancelled booking.");

            // Prevent duplicate status
            var latest = await _repo.GetLatestByBookingAsync(dto.BookingId);
            if (latest?.Status == dto.Status)
                throw new ConflictException(
                    $"Booking {booking.AWBNumber} is already at status '{dto.Status}'.");

            var tracking = new CargoTrackings
            {
                BookingId = dto.BookingId,
                AWBNumber = booking.AWBNumber,
                Status = dto.Status,
                Location = dto.Location.Trim(),
                LocationCode = dto.LocationCode?.Trim().ToUpper() ?? string.Empty,
                Remarks = dto.Remarks?.Trim(),
                UpdatedBy = dto.UpdatedBy?.Trim() ?? "System",
                EventTime = dto.EventTime ?? DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Auto-update booking status based on tracking
            UpdateBookingStatus(booking, dto.Status);

            await _repo.AddAsync(tracking);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Tracking updated: Booking {AWB} → {Status} at {Location}",
                booking.AWBNumber, dto.Status, dto.Location);

            return TrackingEventDto.From(tracking);
        }

        // ── GET TIMELINE BY BOOKING ID ────────────────────────────

        public async Task<TrackingTimelineDto> GetTracking(int bookingId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == bookingId)
                ?? throw new NotFoundException("Booking", bookingId);

            var events = await _repo.GetByBookingIdAsync(bookingId);

            return BuildTimeline(booking, events);
        }

        // ── GET TIMELINE BY AWB (PUBLIC) ──────────────────────────

        public async Task<TrackingTimelineDto> GetTrackingByAWB(string awbNumber)
        {
            if (string.IsNullOrWhiteSpace(awbNumber))
                throw new ValidationException("AWB number is required.");

            var events = await _repo.GetByAWBNumberAsync(awbNumber);

            if (!events.Any())
                throw new NotFoundException(
                    $"No tracking records found for AWB '{awbNumber.ToUpper()}'.");

            var booking = events.First().Booking
                ?? await _context.Bookings
                    .FirstOrDefaultAsync(x => x.AWBNumber == awbNumber.ToUpper())
                ?? throw new NotFoundException(
                    $"Booking with AWB '{awbNumber.ToUpper()}' not found.");

            return BuildTimeline(booking, events);
        }

        // ── HELPER ────────────────────────────────────────────────

        private static TrackingTimelineDto BuildTimeline(
            Bookings.Models.Booking booking,
            List<CargoTrackings> events)
        {
            var latest = events.FirstOrDefault();

            return new TrackingTimelineDto
            {
                BookingId = booking.Id,
                AWBNumber = booking.AWBNumber,
                CustomerName = booking.CustomerName,
                Origin = booking.Origin,
                Destination = booking.Destination,
                Weight = booking.Weight,
                CurrentStatus = latest?.Status.ToString() ?? booking.BookingStatus.ToString(),
                CurrentLocation = latest?.Location ?? booking.Origin,
                LastUpdate = latest?.EventTime,
                IsDelivered = latest?.Status == TrackingStatus.Delivered,
                Timeline = events.Select(TrackingEventDto.From).ToList()
            };
        }

        private static void UpdateBookingStatus(
            Bookings.Models.Booking booking,
            TrackingStatus trackingStatus)
        {
            booking.BookingStatus = trackingStatus switch
            {
                TrackingStatus.Accepted or
                TrackingStatus.InWarehouse => BookingStatus.Confirmed,
                TrackingStatus.LoadedToULD => BookingStatus.AssignedToFlight,
                TrackingStatus.InTransit => BookingStatus.InTransit,
                TrackingStatus.Delivered => BookingStatus.Delivered,
                _ => booking.BookingStatus
            };
        }
    }
}
