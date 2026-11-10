using CargoManagementSystem.API.Common.Events;
using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Common.Results;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Builders;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Events;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.Repository;
using CargoManagementSystem.API.Modules.Notifications.DTOs;
using CargoManagementSystem.API.Modules.Notifications.Models;
using CargoManagementSystem.API.Modules.Notifications.Services;
using CargoManagementSystem.API.Modules.PricingManagement.Models;
using CargoManagementSystem.API.Modules.PricingManagement.Strategies;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Mscc.GenerativeAI.Types;
using System.Net.NetworkInformation;

namespace CargoManagementSystem.API.Modules.Bookings.Services
{
    public class BookingService
    {
        private readonly IBookingRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<BookingService> _logger;
        private readonly NotificationService _notificationService;
        private readonly IPricingStrategyFactory _pricingStrategyFactory;
        private readonly IDomainEventDispatcher _eventDispatcher;


        public BookingService(
            IBookingRepository repo,
             NotificationService notificationService,
            AppDbContext context,
            ILogger<BookingService> logger,
            IPricingStrategyFactory pricingStrategyFactory,
             IDomainEventDispatcher eventDispatcher
               )
        {
            _repo = repo;
            _context = context;
            _notificationService = notificationService;
            _logger = logger;
            _pricingStrategyFactory = pricingStrategyFactory;
            _eventDispatcher = eventDispatcher;

        }

        public async Task<PagedResult<Booking>> GetBookings(
            int page = 1,
            int pageSize = 20,
            string? status = null,
            string? search = null,
            int? flightId = null,
            int? customerId = null,
            DateTime? from = null,
            DateTime? to = null)
        {
            // Business rule: enforce max page size
            // A client passing pageSize=100000 would kill the server
            if (pageSize > 100) pageSize = 100;
            if (pageSize < 1) pageSize = 10;
            if (page < 1) page = 1;

            // Business rule: date range sanity check
            if (from.HasValue && to.HasValue && from > to)
                throw new BusinessException("From date cannot be after To date.");

            // Business rule: limit search term length to prevent abuse
            if (!string.IsNullOrWhiteSpace(search) && search.Length > 100)
                search = search.Substring(0, 100);

            _logger.LogInformation(
                "GetBookings: page={Page}, pageSize={PageSize}, status={Status}, search={Search}",
                page, pageSize, status, search);

            return await _repo.GetAllAsync(
                page, pageSize, status, search,
                flightId, customerId, from, to);
        }
        // ── CREATE ────────────────────────────────────────────────

        public async Task<Result<Booking>> CreateBooking(CreateBookingDto dto, int userId)
        {

            // Validate flight if provided
            if (dto.FlightId.HasValue)
            {
                var flight = await _context.Flights.FirstOrDefaultAsync(x => x.Id == dto.FlightId);

                if (flight == null)
                    return Result<Booking>.Fail($"Flight {dto.FlightId} not found.");

                if (flight.Status == FlightManagement.Models.FlightStatus.Cancelled)
                    return Result<Booking>.Fail(
                        $"Cannot book on flight {flight.FlightNumber} — it is Cancelled.");

                if (flight.Status == FlightManagement.Models.FlightStatus.Departed ||
                    flight.Status == FlightManagement.Models.FlightStatus.Arrived)
                    return Result<Booking>.Fail(
                        $"Cannot book on flight {flight.FlightNumber} — it has already {flight.Status}.");

                if (flight.RemainingCapacity < dto.Weight)
                    return Result<Booking>.Fail(
                        $"Insufficient capacity on {flight.FlightNumber}. " +
                        $"Available: {flight.RemainingCapacity}kg, Requested: {dto.Weight}kg.");

                // Deduct capacity
                flight.RemainingCapacity -= dto.Weight;
            }


            // Validate customer if provided
            if (dto.CustomerId.HasValue)
            {
                var exists = await _context.Customers
        .AnyAsync(x => x.Id == dto.CustomerId && x.IsActive);

                if (!exists)
                    return Result<Booking>.Fail($"Customer {dto.CustomerId} not found or inactive.");
            }

            // ✅ Strategy pattern — picks pricing logic based on ShippingSpeed
            var strategy = _pricingStrategyFactory.GetStrategy(dto.ShippingSpeed);
            var pricingResult = strategy.Calculate(dto.Weight);
            decimal finalCost = dto.ShippingCost > 0 ? dto.ShippingCost : pricingResult.TotalAmount;
            try
            {

                var booking = new BookingBuilder()
               .WithCustomer(dto.CustomerName, dto.CustomerId)
               .WithRoute(dto.Origin, dto.Destination)
               .WithCargo(dto.Weight, dto.Pieces, dto.CargoType, dto.Description)
               .WithShippingCost(dto.ShippingCost)
               .WithFlight(dto.FlightId)
               .WithULD(dto.ULDId)
               .WithUser(userId)
               .WithShippingSpeed(dto.ShippingSpeed)
               .Build();
                _context.Bookings.Add(booking);

                await _context.SaveChangesAsync();

                // await _repo.AddAsync(booking);
                // await _repo.SaveChangesAsync();

                // Auto-create pricing record

                var pricing = new Pricing
                {
                    BookingId = booking.Id,
                    RatePerKg = pricingResult.RatePerKg,
                    WeightCharge = pricingResult.WeightCharge,
                    SecurityCharge = pricingResult.SecuritySurcharge,
                    FuelSurcharge = pricingResult.FuelSurcharge,
                    Tax = pricingResult.Tax,
                    TotalAmount = finalCost,
                    CreatedDate = DateTime.UtcNow
                };
                _context.Pricings.Add(pricing);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Booking {AWB} created by User {UserId} — {Weight}kg {Origin}→{Destination}",
                    booking.AWBNumber, userId, dto.Weight, booking.Origin, booking.Destination);

                // ✅ Observer pattern — raise the event, let subscribers react independently
                await _eventDispatcher.DispatchAsync(new BookingCreatedEvent(
                    booking.Id, booking.AWBNumber, booking.CustomerName,
                    booking.Origin, booking.Destination, booking.Weight));

                return Result<Booking>.Ok(booking);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create booking for {Customer}", dto.CustomerName);
                return Result<Booking>.Fail("An unexpected error occurred creating the booking.");
            }
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<Booking> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Booking", id);
        }

        public async Task<Booking> GetByAWBNumber(string awbNumber)
        {
            return await _repo.GetByAWBNumberAsync(awbNumber)
                ?? throw new NotFoundException($"Booking with AWB '{awbNumber}' not found.");
        }

        public async Task<List<Booking>> GetByCustomer(int customerId)
        {
            return await _repo.GetByCustomerAsync(customerId);
        }

        public async Task<List<Booking>> GetByFlight(int flightId)
        {
            return await _repo.GetByFlightAsync(flightId);
        }

        public async Task<BookingSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }

        public async Task<Result<Booking>> UpdateStatus(int id, BookingStatus newStatus)
        {
            var booking = await _repo.GetByIdAsync(id);
            if (booking == null)
                return Result<Booking>.Fail($"Booking {id} not found.");

            // Cancelling must go through BookingCommandService (restores capacity + writes undo log)
            if (newStatus == BookingStatus.Cancelled)
                return Result<Booking>.Fail(
                    "Use the cancel endpoint to cancel a booking.");

            // Business rules now live in the state objects
            var state = BookingStateFactory.For(booking.BookingStatus);
            if (!state.CanMoveTo(newStatus))
                return Result<Booking>.Fail(
                    $"A booking cannot move from {booking.BookingStatus} to {newStatus}.");

            booking.BookingStatus = newStatus;

            try
            {
                await _repo.SaveChangesAsync();

                if (booking.UserId.HasValue)
                {
                    await _notificationService.NotifyUser(
                        booking.UserId.Value,
                        $"Booking {booking.AWBNumber} — status updated",
                        $"New status: {newStatus}",
                        NotificationType.BookingUpdate,
                        $"/bookings/{booking.Id}");
                }

                return Result<Booking>.Ok(booking);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result<Booking>.Fail(
                    "This booking was modified by another user. " +
                    "Please refresh and try again.");
            }
        }

        public async Task<Booking> AssignToFlight(int id, AssignFlightDto dto)
        {
            var booking = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Booking", id);

            // 1. Repeat call: already assigned to this flight, nothing to do
            if (booking.BookingStatus == BookingStatus.AssignedToFlight
                && booking.FlightId == dto.FlightId)
                return booking;

            // 2. State rule. A booking already on a flight may be moved to a different
            //    flight, so only the other statuses are checked against the table.
            if (booking.BookingStatus != BookingStatus.AssignedToFlight)
            {
                var state = BookingStateFactory.For(booking.BookingStatus);
                if (!state.CanMoveTo(BookingStatus.AssignedToFlight))
                    throw new BusinessException(
                        $"Cannot assign a {booking.BookingStatus} booking to a flight.");
            }

            var flight = await _context.Flights
                .FirstOrDefaultAsync(x => x.Id == dto.FlightId)
                ?? throw new NotFoundException("Flight", dto.FlightId);

            // 3. Capacity. CreateBooking already deducts the weight when it is given a
            //    flightId, so a booking already on THIS flight has its weight reserved.
            var alreadyReservedHere = booking.FlightId == dto.FlightId;

            if (!alreadyReservedHere)
            {
                if (flight.RemainingCapacity < booking.Weight)
                    throw new BusinessException(
                        $"Insufficient capacity on {flight.FlightNumber}. " +
                        $"Available: {flight.RemainingCapacity} kg.");

                // Moving from another flight: give the old flight its capacity back
                if (booking.FlightId.HasValue)
                {
                    var oldFlight = await _context.Flights.FindAsync(booking.FlightId.Value);
                    if (oldFlight != null)
                        oldFlight.RemainingCapacity += booking.Weight;
                }

                flight.RemainingCapacity -= booking.Weight;
            }

            booking.FlightId = dto.FlightId;
            booking.ULDId = dto.ULDId;
            booking.BookingStatus = BookingStatus.AssignedToFlight;

            // One save: booking and both flights commit together or not at all
            await _repo.SaveChangesAsync();
            return booking;
        }
        //public async Task<Booking> AssignToFlight(int id, AssignFlightDto dto)
        //{
        //    var booking = await _repo.GetByIdAsync(id)
        //        ?? throw new NotFoundException("Booking", id);

        //    //if (booking.BookingStatus == BookingStatus.Cancelled)
        //    //    throw new BusinessException("Cannot assign a cancelled booking to a flight.");
        //    if (booking.BookingStatus != BookingStatus.AssignedToFlight)
        //    {
        //        var state = BookingStateFactory.For(booking.BookingStatus);
        //        if (!state.CanMoveTo(BookingStatus.AssignedToFlight))
        //            throw new BusinessException(
        //                $"Cannot assign a {booking.BookingStatus} booking to a flight.");
        //    }

        //    if (booking.BookingStatus == BookingStatus.AssignedToFlight
        //        && booking.FlightId == dto.FlightId)
        //        return booking; 

        //    var flight = await _context.Flights
        //        .FirstOrDefaultAsync(x => x.Id == dto.FlightId)
        //        ?? throw new NotFoundException("Flight", dto.FlightId);

        //    if (flight.RemainingCapacity < booking.Weight)
        //        throw new BusinessException(
        //            $"Insufficient capacity on {flight.FlightNumber}. " +
        //            $"Available: {flight.RemainingCapacity} kg.");

        //    // If previously on another flight, restore that flight's capacity
        //    if (booking.FlightId.HasValue && booking.FlightId != dto.FlightId)
        //    {
        //        var oldFlight = await _context.Flights
        //            .FindAsync(booking.FlightId);
        //        if (oldFlight != null)
        //            oldFlight.RemainingCapacity += booking.Weight;
        //    }

        //    booking.FlightId = dto.FlightId;
        //    booking.ULDId = dto.ULDId;
        //    booking.BookingStatus = BookingStatus.AssignedToFlight;

        //    flight.RemainingCapacity -= booking.Weight;
        //    //await Task.Delay(8000);

        //    await _repo.SaveChangesAsync();
        //    return booking;
        //}

        // ── CANCEL ────────────────────────────────────────────────

        public async Task<string> Cancel(int id)
        {
            var booking = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Booking", id);

            if (booking.BookingStatus == BookingStatus.Cancelled)
                throw new ConflictException("Booking is already cancelled.");

            if (booking.BookingStatus == BookingStatus.Delivered)
                throw new BusinessException("Cannot cancel a delivered booking.");

            // Restore flight capacity
            if (booking.FlightId.HasValue)
            {
                var flight = await _context.Flights.FindAsync(booking.FlightId);
                if (flight != null)
                    flight.RemainingCapacity += booking.Weight;
            }

            booking.BookingStatus = BookingStatus.Cancelled;
            await _repo.SaveChangesAsync();
            _logger.LogInformation("Booking {AWB} cancelled", booking.AWBNumber);
            await _notificationService.Broadcast(new BroadcastNotificationDto
            {
                Title = $"Booking Cancelled — {booking.AWBNumber}",
                Message = $"{booking.CustomerName} | {booking.Origin}→{booking.Destination}",
                Type = NotificationType.Alert,
                Role = "Manager"
            });
            return $"Booking {booking.AWBNumber} cancelled successfully.";
        }

        // ── BACKGROUND JOB ────────────────────────────────────────

        /// <summary>Called by Hangfire every hour to expire stale bookings.</summary>
        public async Task ExpirePendingBookings()
        {
            var cutoff = DateTime.UtcNow.AddHours(-24);
            var stale = await _repo.GetPendingOlderThanAsync(cutoff);

            foreach (var b in stale)
            {
                // Restore flight capacity
                if (b.Flight != null)
                    b.Flight.RemainingCapacity += b.Weight;

                b.BookingStatus = BookingStatus.Expired;
            }

            if (stale.Any())
            {
                await _repo.SaveChangesAsync();
                _logger.LogInformation("Expired {Count} pending bookings", stale.Count);
            }
        }

        // ── HELPERS ───────────────────────────────────────────────

        private static string GenerateAWBNumber()
        {
            // MAS Airlines prefix: 232
            return $"232-{new Random().Next(10000000, 99999999)}";
        }
    }
}
