using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.DangerousGoods.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.DangerousGoods.Repository
{
    public class DangerousGoodsRepository : IDangerousGoodsRepository
    {
        private readonly AppDbContext _context;

        public DangerousGoodsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DangerousGood?> GetByIdAsync(int id)
        {
            return await _context.DangerousGoods
                .Include(x => x.Booking)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<DangerousGood?> GetByBookingIdAsync(int bookingId)
        {
            return await _context.DangerousGoods
                .Include(x => x.Booking)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);
        }

        public async Task<List<DangerousGood>> GetAllAsync(bool? approved = null)
        {
            var query = _context.DangerousGoods
                .Include(x => x.Booking)
                .AsQueryable();

            if (approved.HasValue)
                query = query.Where(x => x.Approved == approved.Value);

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(DangerousGood dg)
        {
            await _context.DangerousGoods.AddAsync(dg);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
