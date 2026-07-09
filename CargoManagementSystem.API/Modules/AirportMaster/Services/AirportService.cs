using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.AirportMaster.DTOs;
using CargoManagementSystem.API.Modules.AirportMaster.Models;
using CargoManagementSystem.API.Modules.AirportMaster.Repository;

namespace CargoManagementSystem.API.Modules.AirportMaster.Services
{
    public class AirportService
    {
        private readonly IAirportRepository _repo;
        private readonly ILogger<AirportService> _logger;

        public AirportService(
            IAirportRepository repo,
            ILogger<AirportService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        // ── CREATE ────────────────────────────────────────────────

        public async Task<Airport> Create(CreateAirportDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.AirportCode))
                errors.Add("Airport code is required.");

            if (dto.AirportCode?.Length != 3)
                errors.Add("Airport code must be exactly 3 letters e.g. KUL, DXB.");

            if (string.IsNullOrWhiteSpace(dto.AirportName))
                errors.Add("Airport name is required.");

            if (string.IsNullOrWhiteSpace(dto.City))
                errors.Add("City is required.");

            if (string.IsNullOrWhiteSpace(dto.Country))
                errors.Add("Country is required.");

            if (!string.IsNullOrWhiteSpace(dto.ICAOCode) && dto.ICAOCode.Length != 4)
                errors.Add("ICAO code must be exactly 4 letters e.g. WMKK.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Check duplicate IATA code
            var existing = await _repo.GetByCodeAsync(dto.AirportCode);
            if (existing != null)
                throw new ConflictException(
                    $"Airport with code '{dto.AirportCode.ToUpper()}' already exists.");

            var airport = new Airport
            {
                AirportCode = dto.AirportCode.Trim().ToUpper(),
                ICAOCode = dto.ICAOCode?.Trim().ToUpper() ?? string.Empty,
                AirportName = dto.AirportName.Trim(),
                City = dto.City.Trim(),
                Country = dto.Country.Trim(),
                CountryCode = dto.CountryCode?.Trim().ToUpper() ?? string.Empty,
                TimeZone = dto.TimeZone?.Trim() ?? string.Empty,
                UTCOffset = dto.UTCOffset?.Trim() ?? string.Empty,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                HasCargoFacility = dto.HasCargoFacility,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(airport);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Airport {Code} — {Name} ({City}, {Country}) added",
                airport.AirportCode, airport.AirportName,
                airport.City, airport.Country);

            return airport;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<Airport> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Airport", id);
        }

        public async Task<Airport> GetByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ValidationException("Airport code is required.");

            return await _repo.GetByCodeAsync(code)
                ?? throw new NotFoundException(
                    $"Airport with code '{code.ToUpper()}' not found.");
        }

        public async Task<List<Airport>> GetAll(
            bool? isActive = null,
            string? country = null,
            bool? hasCargoFacility = null)
        {
            return await _repo.GetAllAsync(isActive, country, hasCargoFacility);
        }

        public async Task<AirportSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }

        // ── UPDATE ────────────────────────────────────────────────

        public async Task<Airport> Update(int id, UpdateAirportDto dto)
        {
            var airport = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Airport", id);

            if (!string.IsNullOrWhiteSpace(dto.ICAOCode) && dto.ICAOCode.Length != 4)
                throw new ValidationException("ICAO code must be exactly 4 letters.");

            // Apply only provided fields
            if (!string.IsNullOrWhiteSpace(dto.ICAOCode))
                airport.ICAOCode = dto.ICAOCode.Trim().ToUpper();

            if (!string.IsNullOrWhiteSpace(dto.AirportName))
                airport.AirportName = dto.AirportName.Trim();

            if (!string.IsNullOrWhiteSpace(dto.City))
                airport.City = dto.City.Trim();

            if (!string.IsNullOrWhiteSpace(dto.Country))
                airport.Country = dto.Country.Trim();

            if (!string.IsNullOrWhiteSpace(dto.CountryCode))
                airport.CountryCode = dto.CountryCode.Trim().ToUpper();

            if (!string.IsNullOrWhiteSpace(dto.TimeZone))
                airport.TimeZone = dto.TimeZone.Trim();

            if (!string.IsNullOrWhiteSpace(dto.UTCOffset))
                airport.UTCOffset = dto.UTCOffset.Trim();

            if (dto.Latitude.HasValue) airport.Latitude = dto.Latitude.Value;
            if (dto.Longitude.HasValue) airport.Longitude = dto.Longitude.Value;

            if (dto.HasCargoFacility.HasValue)
                airport.HasCargoFacility = dto.HasCargoFacility.Value;

            await _repo.SaveChangesAsync();

            _logger.LogInformation("Airport {Code} updated", airport.AirportCode);
            return airport;
        }

        // ── DEACTIVATE / REACTIVATE ───────────────────────────────

        public async Task<string> Deactivate(int id)
        {
            var airport = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Airport", id);

            if (!airport.IsActive)
                throw new ConflictException(
                    $"Airport {airport.AirportCode} is already inactive.");

            airport.IsActive = false;
            await _repo.SaveChangesAsync();

            _logger.LogInformation("Airport {Code} deactivated", airport.AirportCode);
            return $"Airport {airport.AirportCode} — {airport.AirportName} deactivated.";
        }

        public async Task<string> Reactivate(int id)
        {
            var airport = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Airport", id);

            if (airport.IsActive)
                throw new ConflictException(
                    $"Airport {airport.AirportCode} is already active.");

            airport.IsActive = true;
            await _repo.SaveChangesAsync();

            return $"Airport {airport.AirportCode} reactivated.";
        }
    }
}
