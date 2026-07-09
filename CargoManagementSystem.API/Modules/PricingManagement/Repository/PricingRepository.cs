using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.PricingManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.PricingManagement.Repository
{
    public class PricingRepository : IPricingRepository
    {
        private readonly AppDbContext _context;

        public PricingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Pricing?> GetByIdAsync(int id)
        {
            return await _context.Pricings
                .Include(x => x.Booking)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Pricing?> GetByBookingIdAsync(int bookingId)
        {
            return await _context.Pricings
                .Include(x => x.Booking)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);
        }

        public async Task<List<Pricing>> GetAllAsync()
        {
            return await _context.Pricings
                .Include(x => x.Booking)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(Pricing pricing)
        {
            await _context.Pricings.AddAsync(pricing);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
