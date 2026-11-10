using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.FlightManagement.DTOs;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.FlightManagement.Services
{
    public class FlightService
    {
        private readonly IFlightRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<FlightService> _logger;

        // Valid status transitions - prevents invalid state changes
        private static readonly Dictionary<FlightStatus, List<FlightStatus>> ValidTransitions = new()
        {
            [FlightStatus.Scheduled] = new() { FlightStatus.Boarding, FlightStatus.Delayed, FlightStatus.Cancelled },
            [FlightStatus.Boarding] = new() { FlightStatus.Departed, FlightStatus.Delayed, FlightStatus.Cancelled },
            [FlightStatus.Delayed] = new() { FlightStatus.Boarding, FlightStatus.Cancelled },
            [FlightStatus.Departed] = new() { FlightStatus.InFlight },
            [FlightStatus.InFlight] = new() { FlightStatus.Arrived },
            [FlightStatus.Arrived] = new(),
            [FlightStatus.Cancelled] = new()
        };

        public FlightService(
            IFlightRepository repo,
            AppDbContext context,
            ILogger<FlightService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CREATE ────────────────────────────────────────────────

        public async Task<Flight> CreateFlight(CreateFlightDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.FlightNumber))
                errors.Add("Flight number is required.");

            if (string.IsNullOrWhiteSpace(dto.Origin))
                errors.Add("Origin is required.");

            if (string.IsNullOrWhiteSpace(dto.Destination))
                errors.Add("Destination is required.");

            if (dto.Origin?.ToUpper() == dto.Destination?.ToUpper())
                errors.Add("Origin and destination cannot be the same.");

            if (dto.DepartureTime == default)
                errors.Add("Departure time is required.");

            if (dto.ArrivalTime == default)
                errors.Add("Arrival time is required.");

            if (dto.ArrivalTime <= dto.DepartureTime)
                errors.Add("Arrival time must be after departure time.");

            if (dto.DepartureTime < DateTime.UtcNow.AddMinutes(-5))
                errors.Add("Departure time cannot be in the past.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Validate aircraft exists and is active
            var aircraft = await _context.Aircrafts
                .FirstOrDefaultAsync(x => x.Id == dto.AircraftId && x.IsActive)
                ?? throw new NotFoundException("Aircraft", dto.AircraftId);

            // Check duplicate flight on same date
            var duplicate = await _repo.GetByFlightNumberAsync(
                dto.FlightNumber, dto.DepartureTime);

            if (duplicate != null)
                throw new ConflictException(
                    $"Flight {dto.FlightNumber.ToUpper()} already exists on " +
                    $"{dto.DepartureTime:dd MMM yyyy}.");

            var flight = new Flight
            {
                FlightNumber = dto.FlightNumber.Trim().ToUpper(),
                Origin = dto.Origin!.Trim().ToUpper(),
                Destination = dto.Destination!.Trim().ToUpper(),
                DepartureTime = dto.DepartureTime,
                ArrivalTime = dto.ArrivalTime,
                AircraftId = dto.AircraftId,
                Status = FlightStatus.Scheduled,
                RemainingCapacity = aircraft.CargoCapacity,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(flight);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Flight {Number} created: {Origin}→{Destination} on {Date}",
                flight.FlightNumber, flight.Origin,
                flight.Destination, flight.DepartureTime);

            return flight;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<Flight> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Flight", id);
        }

        public async Task<List<Flight>> GetFlights(
            FlightStatus? status = null,
            string? origin = null,
            string? destination = null,
            DateTime? date = null)
        {
            return await _repo.GetAllAsync(status, origin, destination, date);
        }

        public async Task<FlightCapacityDto> GetCapacity(int flightId)
        {
            var exists = await _repo.GetByIdAsync(flightId);
            if (exists == null)
                throw new NotFoundException("Flight", flightId);

            return await _repo.GetCapacityAsync(flightId);
        }

        public async Task<FlightSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        public async Task<Flight> UpdateStatus(int id, UpdateFlightStatusDto dto)
        {
            var flight = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Flight", id);

            // Enforce valid transitions
            if (!ValidTransitions[flight.Status].Contains(dto.Status))
                throw new BusinessException(
                    $"Cannot change flight status from '{flight.Status}' to '{dto.Status}'. " +
                    $"Valid transitions: {string.Join(", ", ValidTransitions[flight.Status])}");

            var oldStatus = flight.Status;
            flight.Status = dto.Status;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Flight {Number} status: {Old} → {New}",
                flight.FlightNumber, oldStatus, dto.Status);

            return flight;
        }

        // ── UPDATE SCHEDULE ───────────────────────────────────────

        public async Task<Flight> UpdateSchedule(int id, UpdateFlightDto dto)
        {
            var flight = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Flight", id);

            if (flight.Status == FlightStatus.Departed ||
                flight.Status == FlightStatus.InFlight ||
                flight.Status == FlightStatus.Arrived ||
                flight.Status == FlightStatus.Cancelled)
                throw new BusinessException(
                    $"Cannot update schedule for a {flight.Status} flight.");

            if (dto.DepartureTime.HasValue)
                flight.DepartureTime = dto.DepartureTime.Value;

            if (dto.ArrivalTime.HasValue)
            {
                if (dto.ArrivalTime.Value <= flight.DepartureTime)
                    throw new BusinessException(
                        "Arrival time must be after departure time.");

                flight.ArrivalTime = dto.ArrivalTime.Value;
            }

            await _repo.SaveChangesAsync();
            return flight;
        }

        // ── CANCEL ────────────────────────────────────────────────

        //public async Task<string> Cancel(int id)
        //{
        //    var flight = await _repo.GetByIdAsync(id)
        //        ?? throw new NotFoundException("Flight", id);

        //    if (flight.Status == FlightStatus.Cancelled)
        //        throw new ConflictException("Flight is already cancelled.");

        //    if (flight.Status == FlightStatus.Arrived)
        //        throw new BusinessException("Cannot cancel an arrived flight.");

        //    if (flight.Status == FlightStatus.InFlight)
        //        throw new BusinessException("Cannot cancel a flight that is in the air.");

        //    flight.Status = FlightStatus.Cancelled;

        //    // Restore capacity on all active bookings
        //    if (flight.Bookings?.Any() == true)
        //    {
        //        foreach (var booking in flight.Bookings
        //            .Where(b => b.BookingStatus != Bookings.Models.BookingStatus.Cancelled))
        //        {
        //            booking.BookingStatus = Bookings.Models.BookingStatus.Cancelled;
        //        }

        //        flight.RemainingCapacity = flight.Aircraft?.CargoCapacity ?? 0;
        //    }

        //    await _repo.SaveChangesAsync();

        //    _logger.LogInformation("Flight {Number} cancelled", flight.FlightNumber);
        //    return $"Flight {flight.FlightNumber} cancelled successfully.";
        //}

        public async Task<string> Cancel(int id)
        {
            var flight = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Flight", id);

            if (flight.Status == FlightStatus.Cancelled)
                throw new ConflictException("Flight is already cancelled.");

            if (flight.Status == FlightStatus.Arrived)
                throw new BusinessException("Cannot cancel an arrived flight.");

            if (flight.Status == FlightStatus.InFlight)
                throw new BusinessException("Cannot cancel a flight that is in the air.");

            flight.Status = FlightStatus.Cancelled;

            var cancelled = 0;

            foreach (var booking in flight.Bookings ?? Enumerable.Empty<Booking>())
            {
                // The State table decides who can be cancelled.
                // Delivered, InTransit, Expired and already-Cancelled bookings skip themselves.
                var state = BookingStateFactory.For(booking.BookingStatus);
                if (!state.CanMoveTo(Bookings.Models.BookingStatus.Cancelled))
                    continue;

                // Give back only the weight this booking actually held
                flight.RemainingCapacity += booking.Weight;
                booking.BookingStatus = Bookings.Models.BookingStatus.Cancelled;
                cancelled++;
            }

            // One save: the flight and all its bookings change together or not at all
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Flight {Number} cancelled, {Count} booking(s) cancelled with it",
                flight.FlightNumber, cancelled);

            return $"Flight {flight.FlightNumber} cancelled successfully. {cancelled} booking(s) cancelled.";
        }
    }
}
