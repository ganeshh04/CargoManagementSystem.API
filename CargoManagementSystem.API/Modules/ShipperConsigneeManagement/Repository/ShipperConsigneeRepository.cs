using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Repository
{
    public class ShipperConsigneeRepository : IShipperConsigneeRepository
    {
        private readonly AppDbContext _context;

        public ShipperConsigneeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ShipperConsignee?> GetByIdAsync(int id)
        {
            return await _context.ShipperConsignees
                .Include(x => x.Booking)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ShipperConsignee?> GetByBookingIdAsync(int bookingId)
        {
            return await _context.ShipperConsignees
                .Include(x => x.Booking)
                    .ThenInclude(b => b.Flight)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);
        }

        public async Task<List<ShipperConsignee>> GetAllAsync()
        {
            return await _context.ShipperConsignees
                .Include(x => x.Booking)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(ShipperConsignee shipperConsignee)
        {
            await _context.ShipperConsignees.AddAsync(shipperConsignee);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
