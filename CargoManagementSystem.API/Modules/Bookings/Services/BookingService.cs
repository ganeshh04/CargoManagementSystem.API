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
            int userId)
        {
            if (request.Weight > 1000)
            {
                throw new Exception(
                    "Cargo exceeds max weight");
            }

            var booking = new Booking
            {
               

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

                ShippingCost = request.ShippingCost,

                UserId = userId


            };

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            return booking;
        }

        private string GenerateAWBNumber()
        {
            Random random = new Random();

            return $"176-{random.Next(10000000, 99999999)}";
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