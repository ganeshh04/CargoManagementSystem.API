using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.PricingManagement.DTOs;
using CargoManagementSystem.API.Modules.PricingManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.PricingManagement.Services
{
    public class PricingService
    {
        private readonly
        AppDbContext _context;

        public PricingService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Pricing>
        Calculate(
        PricingDto request)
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

            decimal weightCharge =
                booking.Weight *
                request.RatePerKg;

            decimal fuel =
                weightCharge *
                request.FuelPercentage
                / 100;

            decimal tax =
                (weightCharge + fuel)
                *
                request.TaxPercentage
                / 100;

            decimal total =
                weightCharge +
                fuel +
                tax;

            var pricing =
            new Pricing
            {
                BookingId =
                    booking.Id,

                RatePerKg =
                    request.RatePerKg,

                WeightCharge =
                    weightCharge,

                FuelSurcharge =
                    fuel,

                Tax =
                    tax,

                TotalAmount =
                    total
            };

            _context.Pricings
            .Add(pricing);

            await _context
            .SaveChangesAsync();

            return pricing;
        }
    }
}