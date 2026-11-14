using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Bookings.States;
using CargoManagementSystem.API.Modules.CargoAllocation.DTOs;
using CargoManagementSystem.API.Modules.CargoAllocation.Repository;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.FlightManagement.States;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.CargoAllocation.Services
{
    public class CargoAllocationService
    {
        private readonly ICargoAllocationRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<CargoAllocationService> _logger;

        public CargoAllocationService(
            ICargoAllocationRepository repo,
            AppDbContext context,
            ILogger<CargoAllocationService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── ALLOCATE ──────────────────────────────────────────────

        public async Task<AllocationResponseDto> Allocate(AllocateCargoDto dto)
        {
            // Load all three entities
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            var flight = await _context.Flights
                .Include(x => x.Aircraft)
                .FirstOrDefaultAsync(x => x.Id == dto.FlightId)
                ?? throw new NotFoundException("Flight", dto.FlightId);

            var uld = await _context.ULDs
                .FirstOrDefaultAsync(x => x.Id == dto.ULDId)
                ?? throw new NotFoundException("ULD", dto.ULDId);

            // ── Business rules ────────────────────────────────────

            //if (booking.BookingStatus == BookingStatus.Cancelled)
            //    throw new BusinessException(
            //        $"Cannot allocate cancelled booking {booking.AWBNumber}.");

            //if (booking.BookingStatus == BookingStatus.Delivered)
            //    throw new BusinessException(
            //        $"Booking {booking.AWBNumber} is already delivered.");

            //if (booking.BookingStatus == BookingStatus.AssignedToFlight)
            //    throw new ConflictException(
            //        $"Booking {booking.AWBNumber} is already assigned to " +
            //        $"flight {booking.Flight?.FlightNumber ?? "another flight"}.");


            // This endpoint doesn't move bookings between flights: deallocate first
            if (booking.BookingStatus == BookingStatus.AssignedToFlight)
                throw new ConflictException(
                    $"Booking {booking.AWBNumber} is already assigned to a flight. Deallocate it first.");

            // Everything else must be allowed by the State table
            // (this blocks Cancelled, Delivered, Expired and InTransit)
            var state = BookingStateFactory.For(booking.BookingStatus);
            if (!state.CanMoveTo(BookingStatus.AssignedToFlight))
                throw new BusinessException(
                    $"Cannot allocate a {booking.BookingStatus} booking ({booking.AWBNumber}).");

            // Flight must be active
            //if (flight.Status == FlightStatus.Departed ||
            //    flight.Status == FlightStatus.Arrived ||
            //    flight.Status == FlightStatus.Cancelled)
            //    throw new BusinessException(
            //        $"Cannot allocate to a {flight.Status} flight.");
            FlightStateFactory.For(flight.Status).EnsureAcceptsBookings();

            // ULD must be on same flight
            if (uld.FlightId.HasValue && uld.FlightId != dto.FlightId)
                throw new BusinessException(
                    $"ULD {uld.ULDNumber} is assigned to a different flight.");
            // CreateBooking already reserved the weight if the booking was created with this flight
            var alreadyReservedHere = booking.FlightId == flight.Id;

            // Flight capacity check
            if (!alreadyReservedHere && booking.Weight > flight.RemainingCapacity)
                throw new BusinessException(
                    $"Flight {flight.FlightNumber} capacity exceeded. " +
                    $"Available: {flight.RemainingCapacity} kg, " +
                    $"Booking: {booking.Weight} kg.");

            // ULD capacity check
            if (uld.CurrentWeight + booking.Weight > uld.MaxWeight)
                throw new BusinessException(
                    $"ULD {uld.ULDNumber} capacity exceeded. " +
                    $"Available: {uld.MaxWeight - uld.CurrentWeight} kg, " +
                    $"Booking: {booking.Weight} kg.");

            // ── Perform allocation ────────────────────────────────

            // If booking was on a different flight before, restore that capacity
            if (booking.FlightId.HasValue && booking.FlightId != dto.FlightId)
            {
                var oldFlight = await _context.Flights
                    .FindAsync(booking.FlightId);
                if (oldFlight != null)
                    oldFlight.RemainingCapacity += booking.Weight;

                // Remove from old ULD
                if (booking.ULDId.HasValue)
                {
                    var oldULD = await _context.ULDs.FindAsync(booking.ULDId);
                    if (oldULD != null)
                        oldULD.CurrentWeight -= booking.Weight;
                }
            }

            booking.FlightId = flight.Id;
            booking.ULDId = uld.Id;
            booking.BookingStatus = BookingStatus.AssignedToFlight;

            if (!alreadyReservedHere)
                flight.RemainingCapacity -= booking.Weight;
            uld.CurrentWeight += booking.Weight;

            // Assign ULD to flight if not already
            if (!uld.FlightId.HasValue)
                uld.FlightId = flight.Id;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Cargo allocated: Booking {AWB} ({Weight} kg) → Flight {Flight} / ULD {ULD}",
                booking.AWBNumber, booking.Weight,
                flight.FlightNumber, uld.ULDNumber);

            return new AllocationResponseDto
            {
                BookingId = booking.Id,
                AWBNumber = booking.AWBNumber,
                CustomerName = booking.CustomerName,
                Origin = booking.Origin,
                Destination = booking.Destination,
                Weight = booking.Weight,
                Status = booking.BookingStatus.ToString(),
                FlightNumber = flight.FlightNumber,
                ULDNumber = uld.ULDNumber,
                ULDRemainingCapacity = uld.MaxWeight - uld.CurrentWeight,
                FlightRemainingCapacity = flight.RemainingCapacity
            };
        }

        // ── DEALLOCATE ────────────────────────────────────────────

        public async Task<string> Deallocate(DeallocateCargoDto dto)
        {
            var booking = await _context.Bookings
                .Include(x => x.Flight)
                .Include(x => x.ULD)
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            if (booking.BookingStatus != BookingStatus.AssignedToFlight)
                throw new BusinessException(
                    $"Booking {booking.AWBNumber} is not currently assigned to a flight.");

            // Restore flight capacity
            if (booking.Flight != null)
                booking.Flight.RemainingCapacity += booking.Weight;

            // Restore ULD capacity
            if (booking.ULD != null)
                booking.ULD.CurrentWeight -= booking.Weight;

            booking.FlightId = null;
            booking.ULDId = null;
            booking.BookingStatus = BookingStatus.Confirmed;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Cargo deallocated: Booking {AWB} — Reason: {Reason}",
                booking.AWBNumber, dto.Reason ?? "No reason given");

            return $"Booking {booking.AWBNumber} deallocated successfully.";
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<List<AllocationResponseDto>> GetAllocations(int? flightId = null)
        {
            var bookings = await _repo.GetAllocatedAsync(flightId);

            return bookings.Select(b => new AllocationResponseDto
            {
                BookingId = b.Id,
                AWBNumber = b.AWBNumber,
                CustomerName = b.CustomerName,
                Origin = b.Origin,
                Destination = b.Destination,
                Weight = b.Weight,
                Status = b.BookingStatus.ToString(),
                FlightNumber = b.Flight?.FlightNumber ?? string.Empty,
                ULDNumber = b.ULD?.ULDNumber ?? string.Empty
            }).ToList();
        }

        public async Task<List<AllocationResponseDto>> GetUnallocated()
        {
            var bookings = await _repo.GetUnallocatedAsync();

            return bookings.Select(b => new AllocationResponseDto
            {
                BookingId = b.Id,
                AWBNumber = b.AWBNumber,
                CustomerName = b.CustomerName,
                Origin = b.Origin,
                Destination = b.Destination,
                Weight = b.Weight,
                Status = b.BookingStatus.ToString()
            }).ToList();
        }

        public async Task<AllocationSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }
    }
}
