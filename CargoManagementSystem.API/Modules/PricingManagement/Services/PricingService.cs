using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.PricingManagement.DTOs;
using CargoManagementSystem.API.Modules.PricingManagement.Models;
using CargoManagementSystem.API.Modules.PricingManagement.Repository;
using Microsoft.EntityFrameworkCore;
using static CargoManagementSystem.API.Modules.PricingManagement.DTOs.PricingResponseDto;

namespace CargoManagementSystem.API.Modules.PricingManagement.Services
{
    public class PricingService
    {
        private readonly IPricingRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<PricingService> _logger;


        public PricingService(
             IPricingRepository repo,
             AppDbContext context,
             ILogger<PricingService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── CALCULATE & SAVE ──────────────────────────────────────

        public async Task<Pricing> Calculate(PricingDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (dto.RatePerKg <= 0)
                errors.Add("Rate per kg must be greater than 0.");

            if (dto.FuelPercentage < 0 || dto.FuelPercentage > 100)
                errors.Add("Fuel percentage must be between 0 and 100.");

            if (dto.TaxPercentage < 0 || dto.TaxPercentage > 100)
                errors.Add("Tax percentage must be between 0 and 100.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Validate booking
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == dto.BookingId)
                ?? throw new NotFoundException("Booking", dto.BookingId);

            // Prevent duplicate pricing for same booking
            var existing = await _repo.GetByBookingIdAsync(dto.BookingId);
            if (existing != null)
                throw new ConflictException(
                    $"Pricing already exists for Booking {booking.AWBNumber}. " +
                    $"Use recalculate instead.");

            // Calculate charges
            var (pricing, _) = CalculateCharges(
                booking.Weight,
                dto.RatePerKg,
                dto.FuelPercentage,
                dto.TaxPercentage,
                dto.SecurityPercentage,
                dto.Currency);

            pricing.BookingId = booking.Id;

            // Update booking shipping cost
            booking.ShippingCost = pricing.TotalAmount;

            await _repo.AddAsync(pricing);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Pricing calculated for Booking {AWB}: {Total} {Currency}",
                booking.AWBNumber, pricing.TotalAmount, pricing.Currency);

            return pricing;
        }


        // ── RECALCULATE ───────────────────────────────────────────

        public async Task<Pricing> Recalculate(int bookingId, RecalculatePricingDto dto)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == bookingId)
                ?? throw new NotFoundException("Booking", bookingId);

            var pricing = await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No pricing found for Booking #{bookingId}. Calculate first.");

            // Use new values or keep existing
            decimal ratePerKg = dto.RatePerKg ?? pricing.RatePerKg;
            decimal fuelPercentage = dto.FuelPercentage ?? pricing.FuelPercentage;
            decimal taxPercentage = dto.TaxPercentage ?? pricing.TaxPercentage;
            decimal securityPercentage = dto.SecurityPercentage ?? 5m;
            string currency = dto.Currency ?? pricing.Currency;

            // Recalculate
            decimal weightCharge = booking.Weight * ratePerKg;
            decimal fuelSurcharge = weightCharge * fuelPercentage / 100;
            decimal security = weightCharge * securityPercentage / 100;
            decimal tax = (weightCharge + fuelSurcharge + security) * taxPercentage / 100;
            decimal total = weightCharge + fuelSurcharge + security + tax;

            // Update pricing record
            pricing.RatePerKg = ratePerKg;
            pricing.WeightCharge = weightCharge;
            pricing.FuelSurcharge = fuelSurcharge;
            pricing.FuelPercentage = fuelPercentage;
            pricing.SecurityCharge = security;
            pricing.Tax = tax;
            pricing.TaxPercentage = taxPercentage;
            pricing.TotalAmount = total;
            pricing.Currency = currency;

            // Update booking cost
            booking.ShippingCost = total;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Pricing recalculated for Booking {AWB}: {Total} {Currency}",
                booking.AWBNumber, total, currency);

            return pricing;
        }

        // ── GET QUOTE (no save) ───────────────────────────────────

        public async Task<PricingQuoteDto> GetQuote(
            int bookingId,
            decimal ratePerKg,
            decimal fuelPercentage = 16.67m,
            decimal taxPercentage = 6m,
            decimal securityPercentage = 5m,
            string currency = "USD")
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == bookingId)
                ?? throw new NotFoundException("Booking", bookingId);

            var (pricing, breakdown) = CalculateCharges(
                booking.Weight,
                ratePerKg,
                fuelPercentage,
                taxPercentage,
                securityPercentage,
                currency);

            return new PricingQuoteDto
            {
                Weight = booking.Weight,
                RatePerKg = ratePerKg,
                WeightCharge = pricing.WeightCharge,
                FuelSurcharge = pricing.FuelSurcharge,
                SecurityCharge = pricing.SecurityCharge,
                Tax = pricing.Tax,
                TotalAmount = pricing.TotalAmount,
                Currency = currency,
                Breakdown = breakdown
            };
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<Pricing> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Pricing", id);
        }

        public async Task<Pricing> GetByBooking(int bookingId)
        {
            return await _repo.GetByBookingIdAsync(bookingId)
                ?? throw new NotFoundException(
                    $"No pricing found for Booking #{bookingId}.");
        }

        public async Task<List<Pricing>> GetAll()
        {
            return await _repo.GetAllAsync();
        }

        // ── HELPER ────────────────────────────────────────────────

        private static (Pricing pricing, string breakdown) CalculateCharges(
            decimal weight,
            decimal ratePerKg,
            decimal fuelPct,
            decimal taxPct,
            decimal securityPct,
            string currency)
        {
            decimal weightCharge = weight * ratePerKg;
            decimal fuelSurcharge = weightCharge * fuelPct / 100;
            decimal security = weightCharge * securityPct / 100;
            decimal tax = (weightCharge + fuelSurcharge + security) * taxPct / 100;
            decimal total = weightCharge + fuelSurcharge + security + tax;

            var pricing = new Pricing
            {
                RatePerKg = ratePerKg,
                WeightCharge = Math.Round(weightCharge, 2),
                FuelSurcharge = Math.Round(fuelSurcharge, 2),
                FuelPercentage = fuelPct,
                SecurityCharge = Math.Round(security, 2),
                Tax = Math.Round(tax, 2),
                TaxPercentage = taxPct,
                TotalAmount = Math.Round(total, 2),
                Currency = currency,
                CreatedAt = DateTime.UtcNow,
                CreatedDate = DateTime.UtcNow
            };

            var breakdown =
                $"Weight Charge: {weightCharge:N2} | " +
                $"Fuel ({fuelPct}%): {fuelSurcharge:N2} | " +
                $"Security ({securityPct}%): {security:N2} | " +
                $"Tax ({taxPct}%): {tax:N2} | " +
                $"Total: {total:N2} {currency}";

            return (pricing, breakdown);
        }
    }
}