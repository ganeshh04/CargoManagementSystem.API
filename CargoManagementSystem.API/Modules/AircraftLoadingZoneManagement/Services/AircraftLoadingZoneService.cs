using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.DTOs;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Services
{
    public class AircraftLoadingZoneService
    {
        private readonly ILoadingZoneRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<AircraftLoadingZoneService> _logger;

        public AircraftLoadingZoneService(
            ILoadingZoneRepository repo,
            AppDbContext context,
            ILogger<AircraftLoadingZoneService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CREATE ZONE ───────────────────────────────────────────

        public async Task<AircraftLoadingZone> CreateZone(CreateZoneDto dto)
        {
            // Validate
            if (dto.MaxWeight <= 0)
                throw new ValidationException("Max weight must be greater than 0.");

            // Validate flight exists
            var flight = await _context.Flights
                .FirstOrDefaultAsync(x => x.Id == dto.FlightId)
                ?? throw new NotFoundException("Flight", dto.FlightId);

            if (flight.Status == FlightManagement.Models.FlightStatus.Arrived ||
                flight.Status == FlightManagement.Models.FlightStatus.Cancelled)
                throw new BusinessException(
                    $"Cannot create loading zone for a {flight.Status} flight.");

            // Prevent duplicate zone on same flight
            var existing = await _repo.GetByFlightAndZoneAsync(dto.FlightId, dto.Zone);
            if (existing != null)
                throw new ConflictException(
                    $"Zone {dto.Zone} already exists for Flight {flight.FlightNumber}.");

            // Auto-generate zone name if not provided
            var zoneName = dto.ZoneName?.Trim()
                ?? dto.Zone switch
                {
                    ZoneType.ZoneA => "Forward Zone",
                    ZoneType.ZoneB => "Mid Zone",
                    ZoneType.ZoneC => "Aft Zone",
                    _ => dto.Zone.ToString()
                };

            var zone = new AircraftLoadingZone
            {
                FlightId = dto.FlightId,
                Zone = dto.Zone,
                ZoneName = zoneName,
                MaxWeight = dto.MaxWeight,
                CurrentWeight = 0,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(zone);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Zone {Zone} created for Flight {Flight} — Max: {Weight} kg",
                dto.Zone, flight.FlightNumber, dto.MaxWeight);

            return zone;
        }

        // ── ASSIGN ULD TO ZONE ────────────────────────────────────

        public async Task<string> Assign(AssignZoneDto dto)
        {
            // Get ULD
            var uld = await _context.ULDs
                .FirstOrDefaultAsync(x => x.Id == dto.ULDId)
                ?? throw new NotFoundException("ULD", dto.ULDId);

            // Get zone
            var zone = await _repo.GetByIdAsync(dto.ZoneId)
                ?? throw new NotFoundException("Loading Zone", dto.ZoneId);

            // Validate ULD is on same flight as zone
            if (uld.FlightId.HasValue && uld.FlightId != zone.FlightId)
                throw new BusinessException(
                    $"ULD {uld.ULDNumber} is assigned to a different flight " +
                    $"than Zone {zone.Zone}.");

            // Check zone capacity
            if (zone.CurrentWeight + uld.CurrentWeight > zone.MaxWeight)
                throw new BusinessException(
                    $"Zone {zone.Zone} capacity exceeded. " +
                    $"Available: {zone.MaxWeight - zone.CurrentWeight} kg, " +
                    $"ULD weight: {uld.CurrentWeight} kg.");

            // Remove from old zone if reassigning
            if (uld.AircraftLoadingZoneId.HasValue &&
                uld.AircraftLoadingZoneId != dto.ZoneId)
            {
                var oldZone = await _repo.GetByIdAsync(uld.AircraftLoadingZoneId.Value);
                if (oldZone != null)
                    oldZone.CurrentWeight -= uld.CurrentWeight;
            }

            // Assign to new zone
            uld.AircraftLoadingZoneId = zone.Id;
            zone.CurrentWeight += uld.CurrentWeight;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "ULD {ULD} assigned to Zone {Zone} on Flight {Flight}",
                uld.ULDNumber, zone.Zone, zone.Flight?.FlightNumber);

            return $"ULD {uld.ULDNumber} assigned to {zone.ZoneName} " +
                   $"({zone.CurrentWeight}/{zone.MaxWeight} kg).";
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<AircraftLoadingZone> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Loading Zone", id);
        }

        public async Task<List<AircraftLoadingZone>> GetAll()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<FlightZoneSummaryDto> GetFlightZoneSummary(int flightId)
        {
            var flight = await _context.Flights
                .FirstOrDefaultAsync(x => x.Id == flightId)
                ?? throw new NotFoundException("Flight", flightId);

            var zones = await _repo.GetByFlightAsync(flightId);

            decimal totalMax = zones.Sum(x => x.MaxWeight);
            decimal totalCurrent = zones.Sum(x => x.CurrentWeight);

            // IATA balance check: max 10% variance between zones
            bool isBalanced = true;
            string balanceStatus = "Balanced";

            if (zones.Count > 1)
            {
                decimal avg = totalCurrent / zones.Count;
                decimal tolerance = avg * 0.10m;

                isBalanced = zones.All(x =>
                    Math.Abs(x.CurrentWeight - avg) <= tolerance);

                balanceStatus = isBalanced
                    ? "✅ Balanced — Aircraft cleared"
                    : "⚠️ Imbalanced — Redistribute cargo";
            }

            return new FlightZoneSummaryDto
            {
                FlightId = flightId,
                FlightNumber = flight.FlightNumber,
                TotalMaxWeight = totalMax,
                TotalCurrentWeight = totalCurrent,
                TotalAvailableWeight = totalMax - totalCurrent,
                OverallUtilizationPct = totalMax > 0
                    ? Math.Round(totalCurrent / totalMax * 100, 1)
                    : 0,
                IsBalanced = isBalanced,
                BalanceStatus = balanceStatus,
                Zones = zones.Select(LoadingZoneResponseDto.From).ToList()
            };
        }
    }
}
