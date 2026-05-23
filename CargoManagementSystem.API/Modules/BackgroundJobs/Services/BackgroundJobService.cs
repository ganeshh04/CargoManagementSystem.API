using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AWBManagement.Models;
using CargoManagementSystem.API.Modules.Bookings.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.BackgroundJobs.Services
{
    public class BackgroundJobService
    {
        private readonly AppDbContext _context;

        public BackgroundJobService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task
        ExpirePendingBookings()
        {
            var bookings =
            await _context.Bookings

            .Where(
            x => x.BookingStatus
            == BookingStatus.Pending
            &&

            x.BookingDate
            < DateTime.UtcNow
            .AddHours(-24))

            .ToListAsync();

            foreach (var booking
                    in bookings)
            {
                booking.BookingStatus =
                BookingStatus
                .Cancelled;
            }

            await _context
            .SaveChangesAsync();
        }

        public async Task
        SendDailyReport()
        {
            var total =
            await _context
            .Bookings
            .CountAsync();

            Console.WriteLine(
            $"Daily bookings:{total}");
        }

        public async Task
        UpdateAWBDelivered()
        {
            var awbs =
            await _context.AWBs
            .Where(
            x => x.Status ==
            AWBStatus.Arrived)
            .ToListAsync();

            foreach (var awb in awbs)
            {
                awb.Status =
                AWBStatus.Delivered;
            }

            await _context
            .SaveChangesAsync();
        }
    }
}