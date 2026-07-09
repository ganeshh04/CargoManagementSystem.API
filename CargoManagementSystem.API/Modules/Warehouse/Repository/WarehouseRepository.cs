using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Warehouse.DTOs;
using CargoManagementSystem.API.Modules.Warehouse.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Warehouse.Repository
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly AppDbContext _context;

        public WarehouseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<WarehouseCargo?> GetByIdAsync(int id)
        {
            return await _context.WarehouseCargos
                .Include(x => x.Booking)
                    .ThenInclude(b => b.Flight)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<WarehouseCargo?> GetByBookingIdAsync(int bookingId)
        {
            return await _context.WarehouseCargos
                .Include(x => x.Booking)
                    .ThenInclude(b => b.Flight)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);
        }

        public async Task<List<WarehouseCargo>> GetAllAsync(WarehouseStatus? status = null)
        {
            var query = _context.WarehouseCargos
                .Include(x => x.Booking)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return await query
                .OrderByDescending(x => x.CheckInTime)
                .ToListAsync();
        }

        public async Task<WarehouseSummaryDto> GetSummaryAsync()
        {
            var records = await _context.WarehouseCargos.ToListAsync();

            return new WarehouseSummaryDto
            {
                Total            = records.Count,
                CheckedIn        = records.Count(x => x.Status == WarehouseStatus.CheckedIn),
                Scanned          = records.Count(x => x.Status == WarehouseStatus.Scanned),
                ReadyForLoading  = records.Count(x => x.Status == WarehouseStatus.ReadyForLoading),
                Released         = records.Count(x => x.Status == WarehouseStatus.Released),
                Damaged          = records.Count(x => x.Status == WarehouseStatus.Damaged),
                Missing          = records.Count(x => x.Status == WarehouseStatus.Missing),
                TotalWeight      = records.Sum(x => x.Weight)
            };
        }

        public async Task AddAsync(WarehouseCargo cargo)
        {
            await _context.WarehouseCargos.AddAsync(cargo);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
