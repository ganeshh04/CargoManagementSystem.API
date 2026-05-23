using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AircraftMaster.DTOs;
using CargoManagementSystem.API.Modules.AircraftMaster.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.AircraftMaster.Services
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
        Create(CreateAircraftDto request)
        {
            var exists =
                await _context.Aircrafts
                .AnyAsync(
                x => x.RegistrationNumber
                ==
                request.RegistrationNumber);

            if (exists)
            {
                throw new Exception(
                "Registration already exists");
            }

            var aircraft =
                new Aircraft
                {
                    RegistrationNumber =
                    request.RegistrationNumber,

                    AircraftType =
                    request.AircraftType,

                    CargoDeckLayout =
                    request.CargoDeckLayout,

                    MaxTakeoffWeight =
                    request.MaxTakeoffWeight,

                    CargoCapacity =
                    request.CargoCapacity,

                    Length =
                    request.Length,

                    Width =
                    request.Width,

                    Height =
                    request.Height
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
    }
}