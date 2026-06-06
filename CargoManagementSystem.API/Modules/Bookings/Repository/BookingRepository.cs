using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Bookings.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly AppDbContext _context;

        public BookingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(x => x.User)
                .Include(x => x.Flight).ThenInclude(f => f!.Aircraft)
                .Include(x => x.Customer)
                .Include(x => x.ULD)
                .Include(x => x.Pricing)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Booking?> GetByAWBNumberAsync(string awbNumber)
        {
            return await _context.Bookings
                .Include(x => x.Flight)
                .Include(x => x.Customer)
                .Include(x => x.Pricing)
                .FirstOrDefaultAsync(x => x.AWBNumber == awbNumber);
        }

        public async Task<List<Booking>> GetAllAsync(
            BookingStatus? status = null,
            int? flightId = null,
            int? customerId = null,
            DateTime? from = null,
            DateTime? to = null)
        {
            var query = _context.Bookings
                .Include(x => x.Flight)
                .Include(x => x.Customer)
                .Include(x => x.Pricing)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(x => x.BookingStatus == status.Value);

            if (flightId.HasValue)
                query = query.Where(x => x.FlightId == flightId.Value);

            if (customerId.HasValue)
                query = query.Where(x => x.CustomerId == customerId.Value);

            if (from.HasValue)
                query = query.Where(x => x.BookingDate >= from.Value);

            if (to.HasValue)
                query = query.Where(x => x.BookingDate <= to.Value);

            return await query
                .OrderByDescending(x => x.BookingDate)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetByCustomerAsync(int customerId)
        {
            return await _context.Bookings
                .Include(x => x.Flight)
                .Include(x => x.Pricing)
                .Where(x => x.CustomerId == customerId)
                .OrderByDescending(x => x.BookingDate)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetByFlightAsync(int flightId)
        {
            return await _context.Bookings
                .Include(x => x.Customer)
                .Include(x => x.ULD)
                .Include(x => x.Pricing)
                .Where(x => x.FlightId == flightId)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetPendingOlderThanAsync(DateTime cutoff)
        {
            return await _context.Bookings
                .Include(x => x.Flight)
                .Where(x => x.BookingStatus == BookingStatus.Pending
                         && x.BookingDate < cutoff)
                .ToListAsync();
        }

        public async Task<BookingSummaryDto> GetSummaryAsync()
        {
            var bookings = await _context.Bookings
                .Include(x => x.Pricing)
                .ToListAsync();

            return new BookingSummaryDto
            {
                Total           = bookings.Count,
                Pending         = bookings.Count(x => x.BookingStatus == BookingStatus.Pending),
                Confirmed       = bookings.Count(x => x.BookingStatus == BookingStatus.Confirmed),
                AssignedToFlight = bookings.Count(x => x.BookingStatus == BookingStatus.AssignedToFlight),
                InTransit       = bookings.Count(x => x.BookingStatus == BookingStatus.InTransit),
                Delivered       = bookings.Count(x => x.BookingStatus == BookingStatus.Delivered),
                Cancelled       = bookings.Count(x => x.BookingStatus == BookingStatus.Cancelled),
                TotalWeight     = bookings.Sum(x => x.Weight),
                TotalRevenue    = bookings
                    .Where(x => x.Pricing != null)
                    .Sum(x => x.Pricing!.TotalAmount)
            };
        }

        public async Task AddAsync(Booking booking)
        {
            await _context.Bookings.AddAsync(booking);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
