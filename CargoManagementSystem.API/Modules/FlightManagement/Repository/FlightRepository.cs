using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.FlightManagement.DTOs;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.FlightManagement.Repository
{
    public class FlightRepository : IFlightRepository
    {
        private readonly AppDbContext _context;

        public FlightRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Flight?> GetByIdAsync(int id)
        {
            return await _context.Flights
                .Include(x => x.Aircraft)
                .Include(x => x.Bookings).ThenInclude(b => b.Customer)
                .Include(x => x.ULDs)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Flight?> GetByFlightNumberAsync(
            string flightNumber,
            DateTime date)
        {
            return await _context.Flights
                .FirstOrDefaultAsync(x =>
                    x.FlightNumber.ToUpper() == flightNumber.ToUpper() &&
                    x.DepartureTime.Date == date.Date);
        }

        public async Task<List<Flight>> GetAllAsync(
            FlightStatus? status = null,
            string? origin = null,
            string? destination = null,
            DateTime? date = null)
        {
            var query = _context.Flights
                .Include(x => x.Aircraft)
                .Include(x => x.Bookings)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            if (!string.IsNullOrEmpty(origin))
                query = query.Where(x =>
                    x.Origin.ToUpper() == origin.ToUpper());

            if (!string.IsNullOrEmpty(destination))
                query = query.Where(x =>
                    x.Destination.ToUpper() == destination.ToUpper());

            if (date.HasValue)
                query = query.Where(x =>
                    x.DepartureTime.Date == date.Value.Date);

            return await query
                .OrderBy(x => x.DepartureTime)
                .ToListAsync();
        }

        public async Task<FlightCapacityDto> GetCapacityAsync(int flightId)
        {
            var flight = await _context.Flights
                .Include(x => x.Aircraft)
                .Include(x => x.Bookings)
                .Include(x => x.ULDs)
                .FirstOrDefaultAsync(x => x.Id == flightId);

            if (flight == null)
                return new FlightCapacityDto();

            var totalCapacity = flight.Aircraft?.CargoCapacity ?? 0;
            var usedCapacity  = totalCapacity - flight.RemainingCapacity;

            return new FlightCapacityDto
            {
                FlightId          = flight.Id,
                FlightNumber      = flight.FlightNumber,
                Origin            = flight.Origin,
                Destination       = flight.Destination,
                TotalCapacity     = totalCapacity,
                UsedCapacity      = usedCapacity,
                RemainingCapacity = flight.RemainingCapacity,
                UtilizationPct    = totalCapacity > 0
                    ? Math.Round(usedCapacity / totalCapacity * 100, 1)
                    : 0,
                TotalBookings     = flight.Bookings?.Count(b =>
                    b.BookingStatus != BookingStatus.Cancelled &&
                    b.BookingStatus != BookingStatus.Expired) ?? 0,
                TotalULDs         = flight.ULDs?.Count ?? 0
            };
        }

        public async Task<FlightSummaryDto> GetSummaryAsync()
        {
            var today   = DateTime.UtcNow.Date;
            var flights = await _context.Flights.ToListAsync();

            return new FlightSummaryDto
            {
                Total        = flights.Count,
                Scheduled    = flights.Count(x => x.Status == FlightStatus.Scheduled),
                Boarding     = flights.Count(x => x.Status == FlightStatus.Boarding),
                InFlight     = flights.Count(x => x.Status == FlightStatus.InFlight),
                Arrived      = flights.Count(x => x.Status == FlightStatus.Arrived),
                Delayed      = flights.Count(x => x.Status == FlightStatus.Delayed),
                Cancelled    = flights.Count(x => x.Status == FlightStatus.Cancelled),
                TodayFlights = flights.Count(x => x.DepartureTime.Date == today)
            };
        }

        public async Task AddAsync(Flight flight)
        {
            await _context.Flights.AddAsync(flight);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
