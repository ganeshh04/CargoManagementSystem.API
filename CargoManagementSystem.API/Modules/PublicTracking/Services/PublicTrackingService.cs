using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.PublicTracking.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CargoManagementSystem.API.Modules.PublicTracking.Services
{
    public class PublicTrackingService
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<PublicTrackingService> _logger;
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(2);

        public PublicTrackingService(AppDbContext appDbContext, IMemoryCache memoryCache, ILogger<PublicTrackingService> logger)
        {
            _context = appDbContext;
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public async Task<PublicTrackingResponseDto> GetByAWB(string awbNumber)
        {
            var cacheKey = $"tracking-{awbNumber}";
            if(_memoryCache.TryGetValue(cacheKey,out PublicTrackingResponseDto? cached)&& cached!=null)
            {
                _logger.LogInformation("Tracking for {AWB} served from cache.", awbNumber);
                return cached;

            }
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.AWBNumber == awbNumber.ToUpper());

            if(booking == null)
            {
                throw new NotFoundException($"No shipment found with AWB number {awbNumber}.");
            }

            var events = await _context.CargoTrackings
                .Where(x => x.AWBNumber == awbNumber.ToUpper())
                .OrderByDescending(x => x.EventTime)
                .ToListAsync();

            var result = new PublicTrackingResponseDto
            {
                AwbNumber = booking.AWBNumber,
                CurrentStatus = booking.BookingStatus.ToString(),
                Origin = booking.Origin,
                Destination = booking.Destination,
                Weight = booking.Weight,
                Timeline = events.Select(t => new PublicTrackingEventDto
                {
                    Status = t.Status.ToString(),
                    Location = t.Location,
                    EventTime = t.EventTime.ToString("o")
                }).ToList()
            };

            _memoryCache.Set(cacheKey, result, CacheDuration);

            _logger.LogInformation(
                "Tracking for {AWB} fetched from DB and cached.", awbNumber);

            return result;

        }
    }
}
