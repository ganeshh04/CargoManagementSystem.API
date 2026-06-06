using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AirportMaster.DTOs;
using CargoManagementSystem.API.Modules.AirportMaster.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.AirportMaster.Repository
{
    public class AirportRepository : IAirportRepository
    {
        private readonly AppDbContext _context;

        public AirportRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Airport?> GetByIdAsync(int id)
        {
            return await _context.Airports
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Airport?> GetByCodeAsync(string airportCode)
        {
            return await _context.Airports
                .FirstOrDefaultAsync(x =>
                    x.AirportCode.ToUpper() == airportCode.ToUpper());
        }

        public async Task<List<Airport>> GetAllAsync(
            bool? isActive = null,
            string? country = null,
            bool? hasCargoFacility = null)
        {
            var query = _context.Airports.AsQueryable();

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            if (!string.IsNullOrEmpty(country))
                query = query.Where(x =>
                    x.Country.ToLower().Contains(country.ToLower()) ||
                    x.CountryCode.ToLower() == country.ToLower());

            if (hasCargoFacility.HasValue)
                query = query.Where(x => x.HasCargoFacility == hasCargoFacility.Value);

            return await query
                .OrderBy(x => x.Country)
                .ThenBy(x => x.AirportCode)
                .ToListAsync();
        }

        public async Task<AirportSummaryDto> GetSummaryAsync()
        {
            var airports = await _context.Airports.ToListAsync();

            return new AirportSummaryDto
            {
                Total               = airports.Count,
                Active              = airports.Count(x => x.IsActive),
                WithCargoFacility   = airports.Count(x => x.HasCargoFacility && x.IsActive),
                TotalCountries      = airports.Select(x => x.Country).Distinct().Count()
            };
        }

        public async Task AddAsync(Airport airport)
        {
            await _context.Airports.AddAsync(airport);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
