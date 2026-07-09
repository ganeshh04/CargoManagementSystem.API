using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules
.ULDPositionAssignment.DTOs;
using CargoManagementSystem.API.Modules.ULDPositionAssignment.Models;
using CargoManagementSystem.API.Modules.ULDPositionAssignment.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules
.ULDPositionAssignment.Services
{
    public class ULDPositionService
    {
        private readonly IULDPositionRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<ULDPositionService> _logger;

        public ULDPositionService(
              IULDPositionRepository repo,
              AppDbContext context,
              ILogger<ULDPositionService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CREATE POSITION ───────────────────────────────────────

        public async Task<ULDPosition> CreatePosition(CreateULDPositionDto dto)
        {
            if (dto.MaxWeight <= 0)
                throw new ValidationException("Max weight must be greater than 0.");

            var aircraftExists = await _context.Aircrafts
                .AnyAsync(x => x.Id == dto.AircraftId && x.IsActive);

            if (!aircraftExists)
                throw new NotFoundException("Aircraft", dto.AircraftId);

            var position = new ULDPosition
            {
                Position = dto.Position,
                PositionCode = dto.PositionCode?.Trim().ToUpper()
                               ?? dto.Position.ToString(),
                AircraftId = dto.AircraftId,
                MaxWeight = dto.MaxWeight,
                IsOccupied = false,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(position);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "ULD Position {Code} created for Aircraft {AircraftId}",
                position.PositionCode, dto.AircraftId);

            return position;
        }

        // ── ASSIGN ────────────────────────────────────────────────

        public async Task<string> Assign(AssignULDPositionDto dto)
        {
            // Get ULD
            var uld = await _context.ULDs
                .FirstOrDefaultAsync(x => x.Id == dto.ULDId)
                ?? throw new NotFoundException("ULD", dto.ULDId);

            // Get position
            var position = await _repo.GetByIdAsync(dto.PositionId)
                ?? throw new NotFoundException("ULD Position", dto.PositionId);

            // Position already occupied
            if (position.IsOccupied)
                throw new ConflictException(
                    $"Position {position.PositionCode} is already occupied " +
                    $"by ULD {position.ULD?.ULDNumber}.");

            // ULD too heavy for position
            if (uld.CurrentWeight > position.MaxWeight)
                throw new BusinessException(
                    $"ULD weight ({uld.CurrentWeight} kg) exceeds position " +
                    $"limit ({position.MaxWeight} kg) for {position.PositionCode}.");

            // ULD already in another position
            var existingAssignment = await _context.ULDPositions
                .AnyAsync(x => x.ULDId == dto.ULDId && x.IsOccupied);

            if (existingAssignment)
                throw new ConflictException(
                    $"ULD {uld.ULDNumber} is already assigned to another position.");

            position.IsOccupied = true;
            position.ULDId = uld.Id;
            position.AssignedAt = DateTime.UtcNow;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "ULD {ULD} → Position {Position}",
                uld.ULDNumber, position.PositionCode);

            return $"ULD {uld.ULDNumber} assigned to position {position.PositionCode}.";
        }

        // ── UNASSIGN ──────────────────────────────────────────────

        public async Task<string> Unassign(int positionId)
        {
            var position = await _repo.GetByIdAsync(positionId)
                ?? throw new NotFoundException("ULD Position", positionId);

            if (!position.IsOccupied)
                throw new BusinessException(
                    $"Position {position.PositionCode} is already empty.");

            var uldNumber = position.ULD?.ULDNumber ?? "Unknown";

            position.IsOccupied = false;
            position.ULDId = null;
            position.AssignedAt = null;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "ULD {ULD} unassigned from {Position}",
                uldNumber, position.PositionCode);

            return $"ULD {uldNumber} unassigned from position {position.PositionCode}.";
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<ULDPosition> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("ULD Position", id);
        }

        public async Task<List<ULDPosition>> GetAll(
            int? aircraftId = null,
            bool? isOccupied = null)
        {
            return await _repo.GetAllAsync(aircraftId, isOccupied);
        }

        public async Task<List<ULDPosition>> GetAvailable(int aircraftId)
        {
            return await _repo.GetAvailableAsync(aircraftId);
        }

        public async Task<ULDPositionSummaryDto> GetSummary(int? aircraftId = null)
        {
            return await _repo.GetSummaryAsync(aircraftId);
        }
    }
}