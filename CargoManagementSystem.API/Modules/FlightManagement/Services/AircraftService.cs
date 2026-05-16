using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.FlightManagement.DTOs;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.FlightManagement.Services
{
    public class AircraftService
    {
        private readonly AppDbContext _context;

        public AircraftService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Aircraft>
        CreateAircraft(
            CreateAircraftDto request)
        {
            var aircraft = new Aircraft
            {
             

                AircraftCode =
                    request.AircraftCode,

                AircraftName =
                    request.AircraftName,

                CargoCapacity =
                    request.CargoCapacity
            };

            _context.Aircrafts
                .Add(aircraft);

            await _context
                .SaveChangesAsync();

            return aircraft;
        }

        public async Task<List<Aircraft>>
        GetAll()
        {
            return await _context
                .Aircrafts
                .ToListAsync();
        }

        public async Task<Aircraft?>
        GetById(int id)
        {
            return await _context
                .Aircrafts
                .FirstOrDefaultAsync(
                    x => x.Id == id);
        }
    }
}