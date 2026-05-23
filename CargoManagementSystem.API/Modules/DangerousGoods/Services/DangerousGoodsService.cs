using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.DangerousGoods.DTOs;
using CargoManagementSystem.API.Modules.DangerousGoods.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.DangerousGoods.Services
{
    public class DangerousGoodsService
    {
        private readonly AppDbContext
            _context;

        public DangerousGoodsService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<DangerousGood>
        Create(
        DangerousGoodsDto request)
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

            bool approved =
            ValidateDG(
            request.UNNumber);

            var dg =
            new DangerousGood
            {
                BookingId =
                request.BookingId,

                Classification =
                request.Classification,

                UNNumber =
                request.UNNumber,

                PackagingInstruction =
                request
                .PackagingInstruction,

                Restrictions =
                request.Restrictions,

                Approved =
                approved
            };

            _context.DangerousGoods
            .Add(dg);

            await _context
            .SaveChangesAsync();

            return dg;
        }

        private bool
        ValidateDG(string un)
        {
            var restricted =
            new List<string>
            {
                "UN9999"
            };

            return !restricted
            .Contains(un);
        }
    }
}