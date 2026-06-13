using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.DTOs;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Repository
{
    public class CargoAcceptanceRepository : ICargoAcceptanceRepository
    {
        private readonly AppDbContext _context;

        public CargoAcceptanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CargoAcceptance?> GetByIdAsync(int id)
        {
            return await _context.CargoAcceptances
                .Include(x => x.Booking)
                    .ThenInclude(b => b.Flight)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<CargoAcceptance?> GetByBookingIdAsync(int bookingId)
        {
            return await _context.CargoAcceptances
                .Include(x => x.Booking)
                    .ThenInclude(b => b.Flight)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);
        }

        public async Task<List<CargoAcceptance>> GetAllAsync(
            AcceptanceStatus? status = null)
        {
            var query = _context.CargoAcceptances
                .Include(x => x.Booking)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return await query
                .OrderByDescending(x => x.AcceptedAt)
                .ToListAsync();
        }

        public async Task<AcceptanceSummaryDto> GetSummaryAsync()
        {
            var records = await _context.CargoAcceptances.ToListAsync();
            var total   = records.Count;

            return new AcceptanceSummaryDto
            {
                Total              = total,
                Pending            = records.Count(x => x.Status == AcceptanceStatus.Pending),
                Accepted           = records.Count(x => x.Status == AcceptanceStatus.Accepted),
                Rejected           = records.Count(x => x.Status == AcceptanceStatus.Rejected),
                PartialAcceptance  = records.Count(x => x.Status == AcceptanceStatus.PartialAcceptance),
                OnHold             = records.Count(x => x.Status == AcceptanceStatus.OnHold),
                AcceptanceRate     = total > 0
                    ? Math.Round(
                        (decimal)records.Count(x =>
                            x.Status == AcceptanceStatus.Accepted ||
                            x.Status == AcceptanceStatus.PartialAcceptance)
                        / total * 100, 1)
                    : 0
            };
        }

        public async Task AddAsync(CargoAcceptance acceptance)
        {
            await _context.CargoAcceptances.AddAsync(acceptance);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
