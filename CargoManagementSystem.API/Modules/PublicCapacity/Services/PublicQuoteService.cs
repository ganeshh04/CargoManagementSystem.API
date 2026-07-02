using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.PublicCapacity.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.PublicCapacity.Services
{
    public class PublicQuoteService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PublicQuoteService> _logger;

        public PublicQuoteService(AppDbContext context, ILogger<PublicQuoteService> logger)
        {
            _context = context;
            _logger = logger;

        }

        public async Task<PublicQuoteResponseDto> CalculateQuote(PublicQuoteRequestDto dto)
        {
            var errors=new List<string>();
            if(dto.WeightKg<=0)
            {
                errors.Add("Weight must be greater than 0.");
            }
            if (string.IsNullOrWhiteSpace(dto.Origin))
            {
                errors.Add("Origin is required");
            }
            if (string.IsNullOrWhiteSpace(dto.Destination))
            {
                errors.Add("Destination is Required");
            }
            if (!string.IsNullOrWhiteSpace(dto.Origin) &&
                !string.IsNullOrWhiteSpace(dto.Destination) &&
                dto.Origin.Trim().ToUpper() == dto.Destination.Trim().ToUpper()) 
                errors.Add("Origin and destination cannot be the same.");

            if (errors.Any())
            {
                throw new ValidationException(errors);
            }

            var latestPricing= await _context.Pricings.OrderByDescending(x => x.CreatedAt).
                FirstOrDefaultAsync();

            var baseRate=latestPricing?.RatePerKg ?? 15.00m;

            var weightCharge= baseRate * dto.WeightKg;
            var fuelSurcharge= weightCharge * 0.1667m;
            var securityCharge = weightCharge * 0.05m;
            var tax = (weightCharge + fuelSurcharge + securityCharge) * 0.06m;
            var totalAmount = weightCharge + fuelSurcharge + securityCharge + tax;

            return new PublicQuoteResponseDto
            {
                Origin = dto.Origin.Trim().ToUpper(),
                Destination = dto.Destination.Trim().ToUpper(),
                WeightKg = dto.WeightKg,
                BaseRatePerKg = baseRate,
                WeightCharge = weightCharge,
                FuelSurcharge = fuelSurcharge,
                SecurityCharge = securityCharge,
                Tax = tax,
                TotalAmount = totalAmount,
                Currency = "USD",
                QuotedAt = DateTime.UtcNow.ToString("o")
            };




        }

    }
}
