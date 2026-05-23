using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.SpecialCargoManagement.DTOs;
using CargoManagementSystem.API.Modules.SpecialCargoManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.SpecialCargoManagement.Services
{
    public class SpecialCargoService
    {
        private readonly
        AppDbContext _context;

        public SpecialCargoService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<SpecialCargo>
        Create(
            SpecialCargoDto request)
        {
            var booking =
            await _context.Bookings
            .FirstOrDefaultAsync(
            x => x.Id ==
            request.BookingId);

            if (booking == null)
            {
                throw new Exception(
                "Booking not found");
            }

            var cargo =
            new SpecialCargo
            {
                BookingId =
                request.BookingId,

                CargoType =
                request.CargoType,

                HandlingInstructions =
                request
                .HandlingInstructions,

                StorageRequirement =
                request
                .StorageRequirement,

                Approved = true
            };

            _context.SpecialCargos
            .Add(cargo);

            await _context
            .SaveChangesAsync();

            return cargo;
        }

        public async Task<List<SpecialCargo>>
        GetAll()
        {
            return await _context
            .SpecialCargos
            .ToListAsync();
        }
    }
}