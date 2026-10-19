using CargoManagementSystem.API.Common.Results;
using CargoManagementSystem.API.Modules.Bookings.Caching;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CargoManagementSystem.API.Modules.Bookings.Repository
{
    public class CachedBookingRepository : IBookingRepository
    {
        // Safety net: even if something bypasses invalidation, data is at most 30s stale
        private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(30);

        private readonly IBookingRepository _inner;
        private readonly IMemoryCache _cache;
        private readonly IBookingCacheInvalidator _invalidator;
        private readonly ILogger<CachedBookingRepository> _logger;

        public CachedBookingRepository(
            IBookingRepository inner,
            IMemoryCache cache,
            IBookingCacheInvalidator invalidator,
            ILogger<CachedBookingRepository> logger)
        {
            _inner = inner;
            _cache = cache;
            _invalidator = invalidator;
            _logger = logger;
        }

        // ── CACHED READS ──────────────────────────────────────────

        public Task<BookingSummaryDto> GetSummaryAsync() =>
            GetOrCreateAsync("bookings:summary", () => _inner.GetSummaryAsync());

        public Task<Booking?> GetByAWBNumberAsync(string awbNumber) =>
            GetOrCreateAsync($"bookings:awb:{awbNumber.Trim().ToUpperInvariant()}",
                () => _inner.GetByAWBNumberAsync(awbNumber));

        public Task<List<Booking>> GetByCustomerAsync(int customerId) =>
            GetOrCreateAsync($"bookings:customer:{customerId}",
                () => _inner.GetByCustomerAsync(customerId));

        public Task<List<Booking>> GetByFlightAsync(int flightId) =>
            GetOrCreateAsync($"bookings:flight:{flightId}",
                () => _inner.GetByFlightAsync(flightId));

        public Task<PagedResult<Booking>> GetAllAsync(
            int page = 1, int pageSize = 20, string? status = null, string? search = null,
            int? flightId = null, int? customerId = null,
            DateTime? from = null, DateTime? to = null)
        {
            // Don't cache free-text searches: every distinct search string would
            // create its own entry, so unlimited memory growth is possible.
            if (!string.IsNullOrWhiteSpace(search))
                return _inner.GetAllAsync(page, pageSize, status, search, flightId, customerId, from, to);

            var key = $"bookings:list:{page}:{pageSize}:{status}:{flightId}:{customerId}:{from:O}:{to:O}";
            return GetOrCreateAsync(key,
                () => _inner.GetAllAsync(page, pageSize, status, search, flightId, customerId, from, to));
        }

        // ── PASS-THROUGH (never cached) ───────────────────────────

        // Write paths load, modify, then SaveChanges on this entity,
        // so it must be tracked by THIS request's DbContext. ETag also needs a fresh RowVersion.
        public Task<Booking?> GetByIdAsync(int id) => _inner.GetByIdAsync(id);

        // Background job modifies these
        public Task<List<Booking>> GetPendingOlderThanAsync(DateTime cutoff) =>
            _inner.GetPendingOlderThanAsync(cutoff);

        public Task AddAsync(Booking booking) => _inner.AddAsync(booking);

        // ── WRITE → INVALIDATE ────────────────────────────────────

        public async Task SaveChangesAsync()
        {
            await _inner.SaveChangesAsync();
            // Invalidate AFTER the save: invalidating first would let a concurrent
            // reader re-cache the old data before the commit lands.
            _invalidator.InvalidateAll();
            _logger.LogInformation("Booking cache invalidated after SaveChanges");
        }

        // ── HELPER ────────────────────────────────────────────────

        private async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory)
        {
            if (_cache.TryGetValue(key, out T? cached) && cached is not null)
            {
                _logger.LogInformation("Cache HIT {Key}", key);
                return cached;
            }

            _logger.LogInformation("Cache MISS {Key}", key);
            var value = await factory();

            if (value is not null)   // never cache "not found"
            {
                _cache.Set(key, value, new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(Ttl)
                    .AddExpirationToken(_invalidator.GetChangeToken()));
            }

            return value;
        }
    }
}