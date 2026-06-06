using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.DTOs;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Repository
{
    public class LoadingZoneRepository : ILoadingZoneRepository
    {
        private readonly AppDbContext _context;

        public LoadingZoneRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AircraftLoadingZone?> GetByIdAsync(int id)
        {
            return await _context.AircraftLoadingZones
                .Include(x => x.Flight)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<AircraftLoadingZone?> GetByFlightAndZoneAsync(
            int flightId,
            ZoneType zone)
        {
            return await _context.AircraftLoadingZones
                .Include(x => x.Flight)
                .FirstOrDefaultAsync(x =>
                    x.FlightId == flightId &&
                    x.Zone == zone);
        }

        public async Task<List<AircraftLoadingZone>> GetByFlightAsync(int flightId)
        {
            return await _context.AircraftLoadingZones
                .Include(x => x.Flight)
                .Where(x => x.FlightId == flightId)
                .OrderBy(x => x.Zone)
                .ToListAsync();
        }

        public async Task<List<AircraftLoadingZone>> GetAllAsync()
        {
            return await _context.AircraftLoadingZones
                .Include(x => x.Flight)
                .OrderBy(x => x.FlightId)
                .ThenBy(x => x.Zone)
                .ToListAsync();
        }

        public async Task AddAsync(AircraftLoadingZone zone)
        {
            await _context.AircraftLoadingZones.AddAsync(zone);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
