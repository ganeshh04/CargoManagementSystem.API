using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.FlightPlanner.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.FlightPlanner.Repository
{
    public class FlightPlanRepository : IFlightPlanRepository
    {
        private readonly AppDbContext _context;

        public FlightPlanRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FlightPlan?> GetByIdAsync(int id)
        {
            return await _context.FlightPlans
                .Include(x => x.Flight)
                    .ThenInclude(f => f.Aircraft)
                .Include(x => x.Flight)
                    .ThenInclude(f => f.Bookings)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<FlightPlan?> GetByFlightIdAsync(int flightId)
        {
            return await _context.FlightPlans
                .Include(x => x.Flight)
                    .ThenInclude(f => f.Aircraft)
                .FirstOrDefaultAsync(x => x.FlightId == flightId);
        }

        public async Task<List<FlightPlan>> GetAllAsync(bool? isFinalized = null)
        {
            var query = _context.FlightPlans
                .Include(x => x.Flight)
                    .ThenInclude(f => f.Aircraft)
                .AsQueryable();

            if (isFinalized.HasValue)
                query = query.Where(x => x.IsFinalized == isFinalized.Value);

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(FlightPlan plan)
        {
            await _context.FlightPlans.AddAsync(plan);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
