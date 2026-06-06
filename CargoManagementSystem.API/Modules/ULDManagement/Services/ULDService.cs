using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.ULDManagement.DTOs;
using CargoManagementSystem.API.Modules.ULDManagement.Models;
using CargoManagementSystem.API.Modules.ULDManagement.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.ULDManagement.Services
{
    public class ULDService
    {
        private readonly IULDRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<ULDService> _logger;

        public ULDService(
            IULDRepository repo,
            AppDbContext context,
            ILogger<ULDService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CREATE ────────────────────────────────────────────────

        public async Task<ULD> Create(CreateULDDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.ULDNumber))
                errors.Add("ULD number is required.");

            if (string.IsNullOrWhiteSpace(dto.ULDType))
                errors.Add("ULD type is required.");

            if (dto.MaxWeight <= 0)
                errors.Add("Max weight must be greater than 0.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Check duplicate ULD number
            var existing = await _repo.GetByULDNumberAsync(dto.ULDNumber);
            if (existing != null)
                throw new ConflictException(
                    $"ULD '{dto.ULDNumber.ToUpper()}' already exists.");

            // Validate flight if provided
            if (dto.FlightId.HasValue)
            {
                var flightExists = await _context.Flights
                    .AnyAsync(x => x.Id == dto.FlightId);

                if (!flightExists)
                    throw new NotFoundException("Flight", dto.FlightId);
            }

            // Validate loading zone if provided
            if (dto.AircraftLoadingZoneId.HasValue)
            {
                var zoneExists = await _context.AircraftLoadingZones
                    .AnyAsync(x => x.Id == dto.AircraftLoadingZoneId);

                if (!zoneExists)
                    throw new NotFoundException(
                        "Aircraft Loading Zone", dto.AircraftLoadingZoneId);
            }

            var uld = new ULD
            {
                ULDNumber = dto.ULDNumber.Trim().ToUpper(),
                ULDType = dto.ULDType.Trim().ToUpper(),
                MaxWeight = dto.MaxWeight,
                CurrentWeight = 0,
                Status = ULDStatus.Available,
                FlightId = dto.FlightId,
                AircraftLoadingZoneId = dto.AircraftLoadingZoneId,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(uld);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "ULD {Number} ({Type}) created — Max: {Weight} kg",
                uld.ULDNumber, uld.ULDType, uld.MaxWeight);

            return uld;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<ULD> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("ULD", id);
        }

        public async Task<ULD> GetByULDNumber(string uldNumber)
        {
            return await _repo.GetByULDNumberAsync(uldNumber)
                ?? throw new NotFoundException(
                    $"ULD '{uldNumber.ToUpper()}' not found.");
        }

        public async Task<List<ULD>> GetAll(
            ULDStatus? status = null,
            int? flightId = null)
        {
            return await _repo.GetAllAsync(status, flightId);
        }

        public async Task<List<ULD>> GetAvailable()
        {
            return await _repo.GetAvailableAsync();
        }

        public async Task<ULDSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }

        // ── ALLOCATE BOOKING TO ULD ───────────────────────────────

        public async Task<string> AllocateCargo(AllocateBookingToULDDto dto)
        {
            var uld = await _repo.GetByIdAsync(dto.ULDId)
                ?? throw new NotFoundException("ULD", dto.ULDId);

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            // Validate ULD is on same flight as booking
            if (uld.FlightId.HasValue && booking.FlightId.HasValue &&
                uld.FlightId != booking.FlightId)
                throw new BusinessException(
                    $"ULD {uld.ULDNumber} is assigned to a different flight " +
                    $"than Booking {booking.AWBNumber}.");

            // Check weight capacity
            if (uld.CurrentWeight + booking.Weight > uld.MaxWeight)
                throw new BusinessException(
                    $"ULD capacity exceeded. " +
                    $"Available: {uld.MaxWeight - uld.CurrentWeight} kg, " +
                    $"Booking weight: {booking.Weight} kg.");

            // Allocate
            booking.ULDId = uld.Id;
            uld.CurrentWeight += booking.Weight;
            uld.Status = uld.CurrentWeight >= uld.MaxWeight
                ? ULDStatus.Loaded
                : ULDStatus.Loading;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Booking {AWB} ({Weight} kg) allocated to ULD {ULD}",
                booking.AWBNumber, booking.Weight, uld.ULDNumber);

            return $"Booking {booking.AWBNumber} ({booking.Weight} kg) " +
                   $"allocated to ULD {uld.ULDNumber}. " +
                   $"ULD utilization: {uld.CurrentWeight}/{uld.MaxWeight} kg.";
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        public async Task<ULD> UpdateStatus(int id, UpdateULDStatusDto dto)
        {
            var uld = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("ULD", id);

            // Validate transition
            if (dto.Status == ULDStatus.Available && uld.CurrentWeight > 0)
                throw new BusinessException(
                    "Cannot mark ULD as Available while it has cargo loaded. " +
                    "Remove all cargo first.");

            uld.Status = dto.Status;
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "ULD {Number} status → {Status}",
                uld.ULDNumber, dto.Status);

            return uld;
        }

        // ── ASSIGN TO FLIGHT ──────────────────────────────────────

        public async Task<string> AssignToFlight(int uldId, int flightId)
        {
            var uld = await _repo.GetByIdAsync(uldId)
                ?? throw new NotFoundException("ULD", uldId);

            var flight = await _context.Flights
                .FirstOrDefaultAsync(x => x.Id == flightId)
                ?? throw new NotFoundException("Flight", flightId);

            if (flight.Status == FlightManagement.Models.FlightStatus.Departed ||
                flight.Status == FlightManagement.Models.FlightStatus.Arrived ||
                flight.Status == FlightManagement.Models.FlightStatus.Cancelled)
                throw new BusinessException(
                    $"Cannot assign ULD to a {flight.Status} flight.");

            uld.FlightId = flightId;
            await _repo.SaveChangesAsync();

            return $"ULD {uld.ULDNumber} assigned to Flight {flight.FlightNumber}.";
        }
    }
}
