using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.AircraftMaster.DTOs;
using CargoManagementSystem.API.Modules.AircraftMaster.Models;
using CargoManagementSystem.API.Modules.AircraftMaster.Repository;

namespace CargoManagementSystem.API.Modules.AircraftMaster.Services
{
    public class AircraftService
    {
        private readonly IAircraftRepository _repo;
        private readonly ILogger<AircraftService> _logger;

        public AircraftService(
            IAircraftRepository repo,
            ILogger<AircraftService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        // ── CREATE ────────────────────────────────────────────────

        public async Task<Aircraft> Create(CreateAircraftDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.RegistrationNumber))
                errors.Add("Registration number is required.");

            if (string.IsNullOrWhiteSpace(dto.AircraftType))
                errors.Add("Aircraft type is required.");

            if (dto.CargoCapacity <= 0)
                errors.Add("Cargo capacity must be greater than 0.");

            if (dto.MaxTakeoffWeight <= 0)
                errors.Add("Max takeoff weight must be greater than 0.");

            if (dto.MaxTakeoffWeight < dto.CargoCapacity)
                errors.Add("Max takeoff weight cannot be less than cargo capacity.");

            if (dto.YearManufactured.HasValue &&
               (dto.YearManufactured < 1950 || dto.YearManufactured > DateTime.UtcNow.Year))
                errors.Add($"Year manufactured must be between 1950 and {DateTime.UtcNow.Year}.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Check duplicate registration
            var existing = await _repo.GetByRegistrationAsync(dto.RegistrationNumber);
            if (existing != null)
                throw new ConflictException(
                    $"Aircraft with registration '{dto.RegistrationNumber}' already exists.");

            var aircraft = new Aircraft
            {
                RegistrationNumber = dto.RegistrationNumber.Trim().ToUpper(),
                AircraftType = dto.AircraftType.Trim(),
                CargoDeckLayout = dto.CargoDeckLayout?.Trim() ?? string.Empty,
                IATACode = dto.IATACode?.Trim().ToUpper() ?? string.Empty,
                Manufacturer = dto.Manufacturer?.Trim() ?? string.Empty,
                MaxTakeoffWeight = dto.MaxTakeoffWeight,
                CargoCapacity = dto.CargoCapacity,
                MaxPayload = dto.MaxPayload > 0 ? dto.MaxPayload : dto.CargoCapacity,
                Length = dto.Length,
                Width = dto.Width,
                Height = dto.Height,
                ULDPositions = dto.ULDPositions,
                YearManufactured = dto.YearManufactured,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(aircraft);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Aircraft {Reg} ({Type}) registered",
                aircraft.RegistrationNumber, aircraft.AircraftType);

            return aircraft;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<Aircraft> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Aircraft", id);
        }

        public async Task<Aircraft> GetByRegistration(string registrationNumber)
        {
            return await _repo.GetByRegistrationAsync(registrationNumber)
                ?? throw new NotFoundException(
                    $"Aircraft with registration '{registrationNumber}' not found.");
        }

        public async Task<List<Aircraft>> GetAll(
            bool? isActive = null,
            string? aircraftType = null)
        {
            return await _repo.GetAllAsync(isActive, aircraftType);
        }

        public async Task<AircraftSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }

        // ── UPDATE ────────────────────────────────────────────────

        public async Task<Aircraft> Update(int id, UpdateAircraftDto dto)
        {
            var aircraft = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Aircraft", id);

            if (dto.MaxTakeoffWeight.HasValue && dto.MaxTakeoffWeight <= 0)
                throw new BusinessException("Max takeoff weight must be greater than 0.");

            if (dto.CargoCapacity.HasValue && dto.CargoCapacity <= 0)
                throw new BusinessException("Cargo capacity must be greater than 0.");

            // Apply only provided fields
            if (!string.IsNullOrWhiteSpace(dto.AircraftType))
                aircraft.AircraftType = dto.AircraftType.Trim();

            if (!string.IsNullOrWhiteSpace(dto.CargoDeckLayout))
                aircraft.CargoDeckLayout = dto.CargoDeckLayout.Trim();

            if (!string.IsNullOrWhiteSpace(dto.IATACode))
                aircraft.IATACode = dto.IATACode.Trim().ToUpper();

            if (!string.IsNullOrWhiteSpace(dto.Manufacturer))
                aircraft.Manufacturer = dto.Manufacturer.Trim();

            if (dto.MaxTakeoffWeight.HasValue)
                aircraft.MaxTakeoffWeight = dto.MaxTakeoffWeight.Value;

            if (dto.CargoCapacity.HasValue)
                aircraft.CargoCapacity = dto.CargoCapacity.Value;

            if (dto.MaxPayload.HasValue)
                aircraft.MaxPayload = dto.MaxPayload.Value;

            if (dto.Length.HasValue) aircraft.Length = dto.Length.Value;
            if (dto.Width.HasValue) aircraft.Width = dto.Width.Value;
            if (dto.Height.HasValue) aircraft.Height = dto.Height.Value;

            if (dto.ULDPositions.HasValue)
                aircraft.ULDPositions = dto.ULDPositions.Value;

            await _repo.SaveChangesAsync();

            _logger.LogInformation("Aircraft {Id} updated", id);
            return aircraft;
        }

        // ── DEACTIVATE / REACTIVATE ───────────────────────────────

        public async Task<string> Deactivate(int id)
        {
            var aircraft = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Aircraft", id);

            if (!aircraft.IsActive)
                throw new ConflictException("Aircraft is already inactive.");

            aircraft.IsActive = false;
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Aircraft {Reg} deactivated", aircraft.RegistrationNumber);

            return $"Aircraft {aircraft.RegistrationNumber} deactivated.";
        }

        public async Task<string> Reactivate(int id)
        {
            var aircraft = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Aircraft", id);

            if (aircraft.IsActive)
                throw new ConflictException("Aircraft is already active.");

            aircraft.IsActive = true;
            await _repo.SaveChangesAsync();

            return $"Aircraft {aircraft.RegistrationNumber} reactivated.";
        }
    }
}
