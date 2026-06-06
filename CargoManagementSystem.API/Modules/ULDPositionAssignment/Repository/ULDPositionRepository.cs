using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.ULDPositionAssignment.DTOs;
using CargoManagementSystem.API.Modules.ULDPositionAssignment.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.ULDPositionAssignment.Repository
{
    public class ULDPositionRepository : IULDPositionRepository
    {
        private readonly AppDbContext _context;
        public ULDPositionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ULDPosition?> GetByIdAsync(int id)
        {
            return await _context.ULDPositions
                .Include(x => x.ULD)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<ULDPosition>> GetAllAsync(
           int? aircraftId = null,
           bool? isOccupied = null)
        {
            var query = _context.ULDPositions
                .Include(x => x.ULD)
                .AsQueryable();

            if (aircraftId.HasValue)
                query = query.Where(x => x.AircraftId == aircraftId.Value);

            if (isOccupied.HasValue)
                query = query.Where(x => x.IsOccupied == isOccupied.Value);

            return await query
                .OrderBy(x => x.Position)
                .ToListAsync();
        }

        public async Task<List<ULDPosition>> GetAvailableAsync(int aircraftId)
        {
            return await _context.ULDPositions
                .Where(x => x.AircraftId == aircraftId && !x.IsOccupied)
                .OrderBy(x => x.Position)
                .ToListAsync();
        }

        public async Task<ULDPositionSummaryDto> GetSummaryAsync(int? aircraftId = null)
        {
            var query = _context.ULDPositions
                .Include(x => x.ULD)
                .AsQueryable();

            if (aircraftId.HasValue)
                query = query.Where(x => x.AircraftId == aircraftId.Value);

            var positions = await query.ToListAsync();

            var occupied = positions.Where(x => x.IsOccupied).ToList();
            var total = positions.Count;

            return new ULDPositionSummaryDto
            {
                TotalPositions = total,
                OccupiedPositions = occupied.Count,
                AvailablePositions = total - occupied.Count,
                OccupancyPct = total > 0
                    ? Math.Round((decimal)occupied.Count / total * 100, 1)
                    : 0,
                TotalMaxWeight = positions.Sum(x => x.MaxWeight),
                TotalLoadedWeight = occupied
                    .Where(x => x.ULD != null)
                    .Sum(x => x.ULD!.CurrentWeight)
            };
        }


        public async Task AddAsync(ULDPosition position)
        {
            await _context.ULDPositions.AddAsync(position);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
