using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AWBManagement.DTOs;
using CargoManagementSystem.API.Modules.AWBManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.AWBManagement.Services
{
    public class AWBService
    {
        private readonly AppDbContext _context;

        public AWBService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<AWB>
        Create(CreateAWBDto request)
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

            var awb = new AWB
            {
                BookingId =
                    request.BookingId,

                AWBNumber =
                    GenerateAWB(),

                ShipperName =
                    request.ShipperName,

                ShipperAddress =
                    request.ShipperAddress,

                ShipperPhone =
                    request.ShipperPhone,

                ConsigneeName =
                    request.ConsigneeName,

                ConsigneeAddress =
                    request.ConsigneeAddress,

                ConsigneePhone =
                    request.ConsigneePhone
            };

            _context.AWBs.Add(awb);

            await _context.SaveChangesAsync();

            return awb;
        }

        public async Task<AWB>
                GetById(int id)
        {
            return await _context.AWBs
            .FirstAsync(x => x.Id == id);
        }
        private string GenerateAWB()
        {
            Random random =
                new Random();

            return "176-" +
            random.Next(
            10000000,
            99999999);
        }

        public async Task<string>
UpdateStatus(
UpdateAWBStatusDto request)
        {
            var awb =
            await _context.AWBs
            .FirstOrDefaultAsync(
            x => x.Id ==
            request.AWBId);

            if (awb == null)
                return "AWB not found";

            awb.Status =
                request.Status;

            awb.LastUpdatedTime =
                DateTime.UtcNow;

            await _context
            .SaveChangesAsync();

            return
            "AWB Updated";
        }
    }
}