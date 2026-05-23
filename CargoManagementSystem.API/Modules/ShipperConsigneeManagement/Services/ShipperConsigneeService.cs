using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules
.ShipperConsigneeManagement.DTOs;

using CargoManagementSystem.API.Modules
.ShipperConsigneeManagement.Models;


using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules
.ShipperConsigneeManagement.Services
{
    public class ShipperConsigneeService
    {
        private readonly
        AppDbContext _context;

        public ShipperConsigneeService(
        AppDbContext context)
        {
            _context = context;
        }

        public async Task<ShipperConsignee>
        Create(
        CreateShipperConsigneeDto request)
        {
            var booking =
            await _context.Bookings
            .FirstOrDefaultAsync(
            x => x.Id ==
            request.BookingId);

            if (booking == null)
            {
                throw new Exception(
                "Booking not found");
            }

            var data =
            new ShipperConsignee
            {
                BookingId =
                request.BookingId,

                ShipperName =
                request.ShipperName,

                ShipperAddress =
                request.ShipperAddress,

                ShipperPhone =
                request.ShipperPhone,

                ShipperEmail =
                request.ShipperEmail,

                ConsigneeName =
                request.ConsigneeName,

                ConsigneeAddress =
                request.ConsigneeAddress,

                ConsigneePhone =
                request.ConsigneePhone,

                ConsigneeEmail =
                request.ConsigneeEmail
            };

            _context
            .ShipperConsignees
            .Add(data);

            await _context
            .SaveChangesAsync();

            return data;
        }

        public async Task<ShipperConsignee>
        GetByBooking(
        int bookingId)
        {
            return await _context
            .ShipperConsignees
            .FirstOrDefaultAsync(
            x => x.BookingId ==
            bookingId);
        }
    }
}