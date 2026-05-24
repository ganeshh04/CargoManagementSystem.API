using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.ULDManagement.DTOs;
using CargoManagementSystem.API.Modules.ULDManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.ULDManagement.Services
{
    public class ULDService
    {
        private readonly AppDbContext _context;

        public ULDService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<ULD>
        Create(CreateULDDto request)
        {
            var uld = new ULD
            {
               

                ULDNumber = request.ULDNumber,

                ULDType = request.ULDType,

                MaxWeight = request.MaxWeight,

                FlightId = request.FlightId,               

                CurrentWeight = 0,
                Status = ULDStatus.Available

            };

            _context.ULDs.Add(uld);

            await _context.SaveChangesAsync();

            return uld;
        }

        public async Task<string>
        AllocateCargo(
            AllocateBookingToULDDto request)
        {
            var uld = await _context.ULDs
                .FirstOrDefaultAsync(
                x => x.Id == request.ULDId);

            var booking =
                await _context.Bookings
                .FirstOrDefaultAsync(
                x => x.Id == request.BookingId);

            if (uld == null || booking == null)
                return "Not Found";

            var totalWeight =
                uld.CurrentWeight +
                booking.Weight;

            if (totalWeight >
                uld.MaxWeight)
            {
                return
                "ULD weight exceeded";
            }

            booking.ULDId = uld.Id;

            uld.CurrentWeight =
                totalWeight;

            await _context.SaveChangesAsync();

            return "Cargo Allocated";
        }
    }
}