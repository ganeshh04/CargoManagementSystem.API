using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AircraftMaster.DTOs;
using CargoManagementSystem.API.Modules.AircraftMaster.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.AircraftMaster.Repository
{
    public class AircraftRepository : IAircraftRepository
    {
        private readonly AppDbContext _context;

        public AircraftRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Aircraft?> GetByIdAsync(int id)
        {
            return await _context.Aircrafts
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Aircraft?> GetByRegistrationAsync(string registrationNumber)
        {
            return await _context.Aircrafts
                .FirstOrDefaultAsync(x =>
                    x.RegistrationNumber.ToUpper() ==
                    registrationNumber.ToUpper());
        }

        public async Task<List<Aircraft>> GetAllAsync(
            bool? isActive = null,
            string? aircraftType = null)
        {
            var query = _context.Aircrafts.AsQueryable();

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            if (!string.IsNullOrEmpty(aircraftType))
                query = query.Where(x => x.AircraftType
                    .ToLower()
                    .Contains(aircraftType.ToLower()));

            return await query
                .OrderBy(x => x.RegistrationNumber)
                .ToListAsync();
        }

        public async Task<AircraftSummaryDto> GetSummaryAsync()
        {
            var aircrafts = await _context.Aircrafts.ToListAsync();

            return new AircraftSummaryDto
            {
                Total                = aircrafts.Count,
                Active               = aircrafts.Count(x => x.IsActive),
                Inactive             = aircrafts.Count(x => !x.IsActive),
                TotalCargoCapacity   = aircrafts.Where(x => x.IsActive).Sum(x => x.CargoCapacity),
                AverageCargoCapacity = aircrafts.Any(x => x.IsActive)
                    ? aircrafts.Where(x => x.IsActive).Average(x => x.CargoCapacity)
                    : 0
            };
        }

        public async Task AddAsync(Aircraft aircraft)
        {
            await _context.Aircrafts.AddAsync(aircraft);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
