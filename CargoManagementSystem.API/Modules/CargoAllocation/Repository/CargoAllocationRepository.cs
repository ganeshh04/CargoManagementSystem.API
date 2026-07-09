using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.CargoAllocation.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.CargoAllocation.Repository
{
    public class CargoAllocationRepository : ICargoAllocationRepository
    {
        private readonly AppDbContext _context;

        public CargoAllocationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Booking>> GetAllocatedAsync(int? flightId = null)
        {
            var query = _context.Bookings
                .Include(x => x.Flight).ThenInclude(f => f.Aircraft)
                .Include(x => x.ULD)
                .Include(x => x.Customer)
                .Where(x => x.FlightId != null && x.ULDId != null &&
                            x.BookingStatus == BookingStatus.AssignedToFlight)
                .AsQueryable();

            if (flightId.HasValue)
                query = query.Where(x => x.FlightId == flightId.Value);

            return await query
                .OrderBy(x => x.Flight!.FlightNumber)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetUnallocatedAsync()
        {
            return await _context.Bookings
                .Include(x => x.Customer)
                .Where(x => x.FlightId == null &&
                            x.BookingStatus == BookingStatus.Confirmed)
                .OrderBy(x => x.BookingDate)
                .ToListAsync();
        }

        public async Task<AllocationSummaryDto> GetSummaryAsync()
        {
            var allocated   = await _context.Bookings
                .Where(x => x.BookingStatus == BookingStatus.AssignedToFlight)
                .ToListAsync();

            var unallocated = await _context.Bookings
                .Where(x => x.BookingStatus == BookingStatus.Confirmed &&
                            x.FlightId == null)
                .CountAsync();

            return new AllocationSummaryDto
            {
                TotalAllocated       = allocated.Count,
                TotalUnallocated     = unallocated,
                TotalAllocatedWeight = allocated.Sum(x => x.Weight)
            };
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
