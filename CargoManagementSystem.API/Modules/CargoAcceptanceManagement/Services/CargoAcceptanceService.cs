using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.DTOs;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Services
{
    public class CargoAcceptanceService
    {
        private readonly AppDbContext _context;

        public CargoAcceptanceService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<string>
        Accept(
            CargoAcceptanceDto request)
        {
            var booking =
                await _context.Bookings
                .FirstOrDefaultAsync(
                x => x.Id ==
                request.BookingId);

            if (booking == null)
                return "Booking not found";

            bool passed =
                request.SecurityChecked
                &&
                request.CargoScreened
                &&
                request.DangerousGoodsValidated
                &&
                request.PackagingVerified
                &&
                request.DocumentationVerified;

            var acceptance =
                new CargoAcceptance
                {
                    BookingId =
                    request.BookingId,

                    SecurityChecked =
                    request.SecurityChecked,

                    CargoScreened =
                    request.CargoScreened,

                    DangerousGoodsValidated =
                    request
                    .DangerousGoodsValidated,

                    PackagingVerified =
                    request
                    .PackagingVerified,

                    DocumentationVerified =
                    request
                    .DocumentationVerified,

                    Remarks =
                    request.Remarks,

                    Status =
                    passed
                    ? AcceptanceStatus.Accepted
                    : AcceptanceStatus.Rejected
                };

            _context.CargoAcceptances
                .Add(acceptance);

            await _context
                .SaveChangesAsync();

            return acceptance.Status
                .ToString();
        }
    }
}