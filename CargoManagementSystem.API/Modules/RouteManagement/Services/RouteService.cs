using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.RouteManagement.DTOs;
using CargoManagementSystem.API.Modules.RouteManagement.Models;
using CargoManagementSystem.API.Modules.RouteManagement.Repository;

namespace CargoManagementSystem.API.Modules.RouteManagement.Services
{
    public class RouteService
    {
        private readonly IRouteRepository _repo;
        private readonly ILogger<RouteService> _logger;

        public RouteService(
            IRouteRepository repo,
            ILogger<RouteService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        // ── CREATE ────────────────────────────────────────────────

        public async Task<CargoRoute> Create(CreateRouteDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.Origin))
                errors.Add("Origin airport code is required.");

            if (string.IsNullOrWhiteSpace(dto.Destination))
                errors.Add("Destination airport code is required.");

            if (dto.Origin?.ToUpper() == dto.Destination?.ToUpper())
                errors.Add("Origin and destination cannot be the same.");

            if (dto.DistanceKm <= 0)
                errors.Add("Distance must be greater than 0 km.");

            if (dto.EstimatedDurationMinutes <= 0)
                errors.Add("Estimated duration must be greater than 0 minutes.");

            // Validate transit stops are not same as origin/destination
            if (!string.IsNullOrWhiteSpace(dto.TransitRoute1))
            {
                if (dto.TransitRoute1.ToUpper() == dto.Origin?.ToUpper())
                    errors.Add("Transit stop 1 cannot be the same as origin.");
                if (dto.TransitRoute1.ToUpper() == dto.Destination?.ToUpper())
                    errors.Add("Transit stop 1 cannot be the same as destination.");
            }

            if (!string.IsNullOrWhiteSpace(dto.TransitRoute2))
            {
                if (string.IsNullOrWhiteSpace(dto.TransitRoute1))
                    errors.Add("Transit stop 1 is required before adding transit stop 2.");
                if (dto.TransitRoute2.ToUpper() == dto.Origin?.ToUpper())
                    errors.Add("Transit stop 2 cannot be the same as origin.");
                if (dto.TransitRoute2.ToUpper() == dto.Destination?.ToUpper())
                    errors.Add("Transit stop 2 cannot be the same as destination.");
                if (dto.TransitRoute2.ToUpper() == dto.TransitRoute1?.ToUpper())
                    errors.Add("Transit stop 2 cannot be the same as transit stop 1.");
            }

            if (errors.Any())
                throw new ValidationException(errors);

            // Check duplicate route
            var existing = await _repo.GetByOriginDestinationAsync(
                dto.Origin!, dto.Destination!);

            if (existing != null)
                throw new ConflictException(
                    $"Route {dto.Origin!.ToUpper()} → {dto.Destination!.ToUpper()} already exists.");

            // Count stops
            int stops = 0;
            if (!string.IsNullOrWhiteSpace(dto.TransitRoute1)) stops++;
            if (!string.IsNullOrWhiteSpace(dto.TransitRoute2)) stops++;

            var route = new CargoRoute
            {
                Origin = dto.Origin!.Trim().ToUpper(),
                Destination = dto.Destination!.Trim().ToUpper(),
                TransitRoute1 = dto.TransitRoute1?.Trim().ToUpper() ?? string.Empty,
                TransitRoute2 = dto.TransitRoute2?.Trim().ToUpper() ?? string.Empty,
                DistanceKm = dto.DistanceKm,
                EstimatedDurationMinutes = dto.EstimatedDurationMinutes,
                BaseRatePerKg = dto.BaseRatePerKg,
                Stops = stops,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Auto-build flight path e.g. KUL → DXB → LHR
            route.FlightPath = BuildPath(route);

            await _repo.AddAsync(route);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Route created: {Path} ({Distance} km)",
                route.FlightPath, route.DistanceKm);

            return route;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<CargoRoute> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Route", id);
        }

        public async Task<List<CargoRoute>> GetAll(bool? isActive = null)
        {
            return await _repo.GetAllAsync(isActive);
        }

        public async Task<List<CargoRoute>> Search(
            string origin,
            string destination)
        {
            if (string.IsNullOrWhiteSpace(origin) &&
                string.IsNullOrWhiteSpace(destination))
                throw new ValidationException(
                    "Please provide at least origin or destination to search.");

            return await _repo.SearchAsync(origin, destination);
        }

        public async Task<RouteSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }

        // ── UPDATE ────────────────────────────────────────────────

        public async Task<CargoRoute> Update(int id, UpdateRouteDto dto)
        {
            var route = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Route", id);

            if (dto.DistanceKm.HasValue && dto.DistanceKm <= 0)
                throw new BusinessException("Distance must be greater than 0.");

            if (dto.EstimatedDurationMinutes.HasValue && dto.EstimatedDurationMinutes <= 0)
                throw new BusinessException("Duration must be greater than 0 minutes.");

            // Apply only provided fields
            if (dto.TransitRoute1 != null)
                route.TransitRoute1 = dto.TransitRoute1.Trim().ToUpper();

            if (dto.TransitRoute2 != null)
                route.TransitRoute2 = dto.TransitRoute2.Trim().ToUpper();

            if (dto.DistanceKm.HasValue)
                route.DistanceKm = dto.DistanceKm.Value;

            if (dto.EstimatedDurationMinutes.HasValue)
                route.EstimatedDurationMinutes = dto.EstimatedDurationMinutes.Value;

            if (dto.BaseRatePerKg.HasValue)
                route.BaseRatePerKg = dto.BaseRatePerKg.Value;

            // Recalculate stops and path
            route.Stops = 0;
            if (!string.IsNullOrEmpty(route.TransitRoute1)) route.Stops++;
            if (!string.IsNullOrEmpty(route.TransitRoute2)) route.Stops++;
            route.FlightPath = BuildPath(route);

            await _repo.SaveChangesAsync();

            _logger.LogInformation("Route {Id} updated: {Path}", id, route.FlightPath);
            return route;
        }

        // ── DEACTIVATE / REACTIVATE ───────────────────────────────

        public async Task<string> Deactivate(int id)
        {
            var route = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Route", id);

            if (!route.IsActive)
                throw new ConflictException("Route is already inactive.");

            route.IsActive = false;
            await _repo.SaveChangesAsync();

            _logger.LogInformation("Route {Path} deactivated", route.FlightPath);
            return $"Route {route.FlightPath} deactivated.";
        }

        public async Task<string> Reactivate(int id)
        {
            var route = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Route", id);

            if (route.IsActive)
                throw new ConflictException("Route is already active.");

            route.IsActive = true;
            await _repo.SaveChangesAsync();

            return $"Route {route.FlightPath} reactivated.";
        }

        // ── HELPER ────────────────────────────────────────────────

        private static string BuildPath(CargoRoute route)
        {
            var parts = new List<string> { route.Origin };

            if (!string.IsNullOrEmpty(route.TransitRoute1))
                parts.Add(route.TransitRoute1);

            if (!string.IsNullOrEmpty(route.TransitRoute2))
                parts.Add(route.TransitRoute2);

            parts.Add(route.Destination);

            return string.Join(" → ", parts);
        }
    }
}
