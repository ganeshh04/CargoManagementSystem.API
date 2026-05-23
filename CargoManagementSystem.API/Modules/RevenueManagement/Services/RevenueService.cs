using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.RevenueManagement.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.RevenueManagement.Services
{
    public class RevenueService
    {
        private readonly AppDbContext _context;

        public RevenueService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<RevenueSummaryDto>
        GetRevenueSummary()
        {
            var pricings =
                await _context.Pricings
                .ToListAsync();

            var totalRevenue =
                pricings.Sum(
                x => x.TotalAmount);

            var shipmentCount =
                pricings.Count();

            return new RevenueSummaryDto
            {
                TotalRevenue =
                    totalRevenue,

                TotalShipments =
                    shipmentCount,

                AverageRevenue =
                    shipmentCount == 0
                    ? 0
                    :
                    totalRevenue /
                    shipmentCount
            };
        }

        public async Task<List<FlightRevenueDto>>
        GetFlightRevenue()
        {
            var data =
                await _context.Bookings

                .Include(
                x => x.Flight)

                .Include(
                x => x.Pricing)

                .Where(
                x => x.FlightId != null)

                .GroupBy(
                x => x.Flight.FlightNumber)

                .Select(
                x => new
                FlightRevenueDto
                {
                    FlightNumber =
                    x.Key,

                    Revenue =
                    x.Sum(
                    y => y.Pricing
                    .TotalAmount),

                    ShipmentCount =
                    x.Count()
                })

                .ToListAsync();

            return data;
        }

        public async Task<List<CargoProfitabilityDto>>
        GetCargoProfitability()
        {
            var result =
            await _context.Bookings

            .Include(
            x => x.Pricing)

            .Select(
            x => new
            CargoProfitabilityDto
            {
                AWBNumber =
                x.AWBNumber,

                Revenue =
                x.Pricing
                .TotalAmount,

                EstimatedCost =
                x.Weight * 50,

                Profit =
                x.Pricing
                .TotalAmount
                -
                (x.Weight * 50)
            })

            .ToListAsync();

            return result;
        }
    }
}