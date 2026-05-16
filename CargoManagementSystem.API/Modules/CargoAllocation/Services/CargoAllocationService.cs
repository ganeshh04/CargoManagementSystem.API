using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.CargoAllocation.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API
.Modules.CargoAllocation.Services
{
    public class CargoAllocationService
    {
        private readonly AppDbContext
            _context;

        public CargoAllocationService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<string>
        Allocate(
            AllocateCargoDto request)
        {
            var booking =
                await _context.Bookings
                .FirstOrDefaultAsync(
                x => x.Id ==
                request.BookingId);

            if (booking == null)
                return "Booking not found";

            var flight =
                await _context.Flights
                .Include(
                x => x.Aircraft)
                .FirstOrDefaultAsync(
                x => x.Id ==
                request.FlightId);

            if (flight == null)
                return "Flight not found";

            var uld =
                await _context.ULDs
                .FirstOrDefaultAsync(
                x => x.Id ==
                request.ULDId);

            if (uld == null)
                return "ULD not found";

            // flight capacity check

            if (
            booking.Weight >
            flight.RemainingCapacity)
            {
                return
                "Flight capacity exceeded";
            }

            // ULD check

            var totalWeight =
                uld.CurrentWeight +
                booking.Weight;

            if (totalWeight >
                uld.MaxWeight)
            {
                return
                "ULD exceeded";
            }

            booking.Flight =
                flight;

            booking.ULD =
                uld;

            booking.BookingStatus =
                BookingStatus
                .AssignedToFlight;

            flight.RemainingCapacity -=
                booking.Weight;

            uld.CurrentWeight +=
                booking.Weight;

            await _context
                .SaveChangesAsync();

            return
            "Cargo allocated";
        }
    }
}