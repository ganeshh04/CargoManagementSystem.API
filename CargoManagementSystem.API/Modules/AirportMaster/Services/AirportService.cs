using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AirportMaster.DTOs;
using CargoManagementSystem.API.Modules.AirportMaster.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.AirportMaster.Services
{
    public class AirportService
    {
        private readonly AppDbContext _context;

        public AirportService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Airport>
        Create(CreateAirportDto request)
        {
            var exists =
                await _context.Airports
                .AnyAsync(
                x => x.AirportCode
                ==
                request.AirportCode);

            if (exists)
            {
                throw new Exception(
                "Airport code already exists");
            }

            var airport =
                new Airport
                {
                    AirportCode =
                        request.AirportCode,

                    AirportName =
                        request.AirportName,

                    City =
                        request.City,

                    Country =
                        request.Country,

                    TimeZone =
                        request.TimeZone
                };

            _context.Airports
                .Add(airport);

            await _context
                .SaveChangesAsync();

            return airport;
        }

        public async Task<List<Airport>>
        GetAll()
        {
            return await _context
                .Airports
                .OrderBy(
                x => x.AirportCode)
                .ToListAsync();
        }
    }
}