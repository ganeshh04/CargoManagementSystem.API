using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.ULDManagement.DTOs;
using CargoManagementSystem.API.Modules.ULDManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.ULDManagement.Repository
{
    public class ULDRepository : IULDRepository
    {
        private readonly AppDbContext _context;

        public ULDRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ULD?> GetByIdAsync(int id)
        {
            return await _context.ULDs
                .Include(x => x.Flight)
                .Include(x => x.AircraftLoadingZones)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ULD?> GetByULDNumberAsync(string uldNumber)
        {
            return await _context.ULDs
                .Include(x => x.Flight)
                .FirstOrDefaultAsync(x =>
                    x.ULDNumber.ToUpper() == uldNumber.ToUpper());
        }

        public async Task<List<ULD>> GetAllAsync(
            ULDStatus? status = null,
            int? flightId = null)
        {
            var query = _context.ULDs
                .Include(x => x.Flight)
                .Include(x => x.AircraftLoadingZones)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            if (flightId.HasValue)
                query = query.Where(x => x.FlightId == flightId.Value);

            return await query
                .OrderBy(x => x.ULDNumber)
                .ToListAsync();
        }

        public async Task<List<ULD>> GetAvailableAsync()
        {
            return await _context.ULDs
                .Where(x => x.Status == ULDStatus.Available)
                .OrderBy(x => x.ULDNumber)
                .ToListAsync();
        }

        public async Task<ULDSummaryDto> GetSummaryAsync()
        {
            var ulds = await _context.ULDs.ToListAsync();

            var totalCapacity = ulds.Sum(x => x.MaxWeight);
            var totalLoaded   = ulds.Sum(x => x.CurrentWeight);

            return new ULDSummaryDto
            {
                Total                 = ulds.Count,
                Available             = ulds.Count(x => x.Status == ULDStatus.Available),
                Loading               = ulds.Count(x => x.Status == ULDStatus.Loading),
                Loaded                = ulds.Count(x => x.Status == ULDStatus.Loaded),
                InTransit             = ulds.Count(x => x.Status == ULDStatus.InTransit),
                UnderMaintenance      = ulds.Count(x => x.Status == ULDStatus.UnderMaintenance),
                TotalCapacity         = totalCapacity,
                TotalLoaded           = totalLoaded,
                OverallUtilizationPct = totalCapacity > 0
                    ? Math.Round(totalLoaded / totalCapacity * 100, 1)
                    : 0
            };
        }

        public async Task AddAsync(ULD uld)
        {
            await _context.ULDs.AddAsync(uld);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
