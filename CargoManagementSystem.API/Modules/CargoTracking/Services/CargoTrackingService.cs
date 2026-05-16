using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.CargoTracking.DTOs;
using CargoManagementSystem.API.Modules.CargoTracking.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.CargoTracking.Services
{
    public class CargoTrackingService
    {
        private readonly AppDbContext _context;

        public CargoTrackingService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<string>
        UpdateTracking(
            TrackingUpdateDto request)
        {
            var booking =
                await _context.Bookings
                .FirstOrDefaultAsync(
                x => x.Id ==
                request.BookingId);

            if (booking == null)
                return "Booking not found";

            var tracking =
                new CargoTrackings
                {

                    BookingId =
                    request.BookingId,

                    Status =
                    request.Status,

                    Location =
                    request.Location,

                    Remarks =
                    request.Remarks
                };

            _context.CargoTrackings
                .Add(tracking);

            await _context
                .SaveChangesAsync();

            return "Tracking Updated";
        }

        public async Task<List<CargoTrackings>>
        GetTracking(int bookingId)
        {
            return await _context
     .CargoTrackings
     .Include(x => x.Booking)
     .Where(x => x.BookingId == bookingId)
     .OrderBy(x => x.EventTime)
     .ToListAsync();
        }
    }
}