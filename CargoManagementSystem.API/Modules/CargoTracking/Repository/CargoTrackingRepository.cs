using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.CargoTracking.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.CargoTracking.Repository
{
    public class CargoTrackingRepository : ICargoTrackingRepository
    {
        private readonly AppDbContext _context;

        public CargoTrackingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CargoTrackings>> GetByBookingIdAsync(int bookingId)
        {
            return await _context.CargoTrackings
                .Include(x => x.Booking)
                .Where(x => x.BookingId == bookingId)
                .OrderByDescending(x => x.EventTime)
                .ToListAsync();
        }

        public async Task<List<CargoTrackings>> GetByAWBNumberAsync(string awbNumber)
        {
            return await _context.CargoTrackings
                .Include(x => x.Booking)
                .Where(x => x.AWBNumber.ToUpper() == awbNumber.ToUpper())
                .OrderByDescending(x => x.EventTime)
                .ToListAsync();
        }

        public async Task<CargoTrackings?> GetLatestByBookingAsync(int bookingId)
        {
            return await _context.CargoTrackings
                .Where(x => x.BookingId == bookingId)
                .OrderByDescending(x => x.EventTime)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(CargoTrackings tracking)
        {
            await _context.CargoTrackings.AddAsync(tracking);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
