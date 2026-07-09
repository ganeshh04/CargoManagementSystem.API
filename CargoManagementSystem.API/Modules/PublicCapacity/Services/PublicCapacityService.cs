using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.PublicCapacity.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CargoManagementSystem.API.Modules.PublicCapacity.Services
{
    public class PublicCapacityService
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<PublicCapacityService> _logger;

        // The cache key — a constant because there's only ever one
        // "current capacity snapshot" shared by every visitor.
        private const string CacheKey = "public-capacity-snapshot";

        // How long a cached result stays valid before we hit the DB again.
        private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(30);

        public PublicCapacityService(
            AppDbContext context,
            IMemoryCache cache,
            ILogger<PublicCapacityService> logger)
        {
            _context = context;
            _cache   = cache;
            _logger  = logger;
        }

        public async Task<PublicCapacityResponseDto> GetCapacitySnapshot()
        {
            // Step 1: ask the cache first.
            if (_cache.TryGetValue(CacheKey, out PublicCapacityResponseDto? cached) &&
                cached != null)
            {
                _logger.LogInformation("Public capacity served from cache.");
                return cached;
            }

            // Step 2: cache miss — actually query the database.
            _logger.LogInformation("Public capacity cache miss — querying database.");

            var now = DateTime.UtcNow;

            var upcomingFlights = await _context.Flights
                .Include(x => x.Aircraft)
                .Where(x =>
                    x.DepartureTime > now &&
                    x.DepartureTime < now.AddDays(14) &&
                    x.Status != FlightStatus.Cancelled &&
                    x.Status != FlightStatus.Arrived)
                .OrderBy(x => x.DepartureTime)
                .ToListAsync();

            var result = new PublicCapacityResponseDto
            {
                LastUpdated = now,
                Flights = upcomingFlights.Select(f => new PublicFlightCapacityDto
                {
                    FlightNumber       = f.FlightNumber,
                    Origin             = f.Origin,
                    Destination        = f.Destination,
                    DepartureTime      = f.DepartureTime,
                    AvailabilityStatus = ComputeAvailabilityStatus(f)
                }).ToList()
            };

            // Step 3: store it for the next 30 seconds.
            _cache.Set(CacheKey, result, CacheDuration);

            return result;
        }

        // This is the only place raw capacity numbers are touched —
        // they go in, a category comes out. The numbers themselves
        // never leave this method.
        private static string ComputeAvailabilityStatus(Flight flight)
        {
            var totalCapacity = flight.Aircraft?.CargoCapacity ?? 0;
            if (totalCapacity <= 0)
                return "Available";

            var usedPct = (totalCapacity - flight.RemainingCapacity) / totalCapacity * 100;

            return usedPct switch
            {
                >= 95 => "Full",
                >= 75 => "Limited",
                _     => "Available"
            };
        }
    }
}
