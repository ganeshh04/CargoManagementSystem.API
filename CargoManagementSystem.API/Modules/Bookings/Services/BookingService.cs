using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.DTOs;
using CargoManagementSystem.API.Modules.Bookings.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Bookings.Services
{
    public class BookingService
    {
        private readonly AppDbContext _context;

        public BookingService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Booking> CreateBooking(
            CreateBookingDto request,
            Guid userId)
        {
            if (request.Weight > 1000)
            {
                throw new Exception(
                    "Cargo exceeds max weight");
            }

            var booking = new Booking
            {
                Id = Guid.NewGuid(),

                AWBNumber =
                    GenerateAWBNumber(),

                CustomerName =
                    request.CustomerName,

                Origin =
                    request.Origin,

                Destination =
                    request.Destination,

                Weight =
                    request.Weight,

                UserId = userId
            };

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            return booking;
        }

        private string GenerateAWBNumber()
        {
            return "AWB-" +
                   DateTime.UtcNow.Ticks
                   .ToString()
                   .Substring(8);
        }

        public async Task<List<Booking>>
            GetAll()
        {
            return await _context.Bookings
                .Include(x => x.User)
                .ToListAsync();
        }
    }
}