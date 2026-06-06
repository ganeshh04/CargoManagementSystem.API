using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.RouteManagement.DTOs;
using CargoManagementSystem.API.Modules.RouteManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.RouteManagement.Repository
{
    public class RouteRepository : IRouteRepository
    {
        private readonly AppDbContext _context;

        public RouteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CargoRoute?> GetByIdAsync(int id)
        {
            return await _context.CargoRoutes
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<CargoRoute?> GetByOriginDestinationAsync(
            string origin,
            string destination)
        {
            return await _context.CargoRoutes
                .FirstOrDefaultAsync(x =>
                    x.Origin.ToUpper()      == origin.ToUpper() &&
                    x.Destination.ToUpper() == destination.ToUpper() &&
                    x.IsActive);
        }

        public async Task<List<CargoRoute>> GetAllAsync(bool? isActive = null)
        {
            var query = _context.CargoRoutes.AsQueryable();

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            return await query
                .OrderBy(x => x.Origin)
                .ThenBy(x => x.Destination)
                .ToListAsync();
        }

        public async Task<List<CargoRoute>> SearchAsync(
            string origin,
            string destination)
        {
            var query = _context.CargoRoutes
                .Where(x => x.IsActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(origin))
                query = query.Where(x =>
                    x.Origin.ToUpper() == origin.ToUpper() ||
                    x.TransitRoute1.ToUpper() == origin.ToUpper() ||
                    x.TransitRoute2.ToUpper() == origin.ToUpper());

            if (!string.IsNullOrEmpty(destination))
                query = query.Where(x =>
                    x.Destination.ToUpper() == destination.ToUpper() ||
                    x.TransitRoute1.ToUpper() == destination.ToUpper() ||
                    x.TransitRoute2.ToUpper() == destination.ToUpper());

            return await query
                .OrderBy(x => x.Stops)
                .ThenBy(x => x.DistanceKm)
                .ToListAsync();
        }

        public async Task<RouteSummaryDto> GetSummaryAsync()
        {
            var routes = await _context.CargoRoutes.ToListAsync();

            return new RouteSummaryDto
            {
                Total          = routes.Count,
                Active         = routes.Count(x => x.IsActive),
                DirectRoutes   = routes.Count(x => x.Stops == 0),
                OneStopRoutes  = routes.Count(x => x.Stops == 1),
                TwoStopRoutes  = routes.Count(x => x.Stops == 2)
            };
        }

        public async Task AddAsync(CargoRoute route)
        {
            await _context.CargoRoutes.AddAsync(route);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
