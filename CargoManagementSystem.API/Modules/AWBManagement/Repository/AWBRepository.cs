using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AWBManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.AWBManagement.Repository
{
    public class AWBRepository : IAWBRepository
    {
        private readonly AppDbContext _context;

        public AWBRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AWB?> GetByIdAsync(int id)
        {
            return await _context.AWBs
                .Include(x => x.Booking)
                    .ThenInclude(b => b.Flight)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<AWB?> GetByAWBNumberAsync(string awbNumber)
        {
            return await _context.AWBs
                .Include(x => x.Booking)
                .FirstOrDefaultAsync(x =>
                    x.AWBNumber.ToUpper() == awbNumber.ToUpper());
        }

        public async Task<AWB?> GetByBookingIdAsync(int bookingId)
        {
            return await _context.AWBs
                .Include(x => x.Booking)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);
        }

        public async Task<List<AWB>> GetAllAsync(AWBStatus? status = null)
        {
            var query = _context.AWBs
                .Include(x => x.Booking)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return await query
                .OrderByDescending(x => x.IssueDate)
                .ToListAsync();
        }

        public async Task AddAsync(AWB awb)
        {
            await _context.AWBs.AddAsync(awb);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
