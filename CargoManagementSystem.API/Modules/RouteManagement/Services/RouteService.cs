using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.RouteManagement.DTOs;
using CargoManagementSystem.API.Modules.RouteManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.RouteManagement.Services
{
    public class RouteService
    {
        private readonly AppDbContext _context;

        public RouteService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<CargoRoute>
        Create(CreateRouteDto request)
        {
            var route =
                new CargoRoute
                {
                    Origin =
                        request.Origin,

                    Destination =
                        request.Destination,

                    TransitRoute1 =
                        request.TransitRoute1,

                    TransitRoute2 =
                        request.TransitRoute2,

                    DistanceKm =
                        request.DistanceKm
                };

            route.FlightPath =
                BuildPath(route);

            _context.CargoRoutes
                .Add(route);

            await _context
                .SaveChangesAsync();

            return route;
        }

        private string BuildPath(
            CargoRoute route)
        {
            var path =
            route.Origin;

            if (!string.IsNullOrEmpty(
                route.TransitRoute1))
            {
                path +=
                " → " +
                route.TransitRoute1;
            }

            if (!string.IsNullOrEmpty(
                route.TransitRoute2))
            {
                path +=
                " → " +
                route.TransitRoute2;
            }

            path +=
            " → " +
            route.Destination;

            return path;
        }

        public async Task<List<CargoRoute>>
        GetAll()
        {
            return await _context
                .CargoRoutes
                .ToListAsync();
        }
    }
}