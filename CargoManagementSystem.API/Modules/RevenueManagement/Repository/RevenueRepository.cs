using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.RevenueManagement.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.RevenueManagement.Repository
{
    public class RevenueRepository : IRevenueRepository
    {
        private readonly AppDbContext _context;

        public RevenueRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RevenueSummaryDto> GetRevenueSummaryAsync()
        {
            var pricings = await _context.Pricings.ToListAsync();

            var totalRevenue  = pricings.Sum(x => x.TotalAmount);
            var shipmentCount = pricings.Count;

            var now            = DateTime.UtcNow;
            var thisMonthStart = new DateTime(now.Year, now.Month, 1);
            var lastMonthStart = thisMonthStart.AddMonths(-1);

            var thisMonthRevenue = pricings
                .Where(x => x.CreatedAt >= thisMonthStart)
                .Sum(x => x.TotalAmount);

            var lastMonthRevenue = pricings
                .Where(x => x.CreatedAt >= lastMonthStart && x.CreatedAt < thisMonthStart)
                .Sum(x => x.TotalAmount);

            decimal growthPct = lastMonthRevenue > 0
                ? Math.Round((thisMonthRevenue - lastMonthRevenue) / lastMonthRevenue * 100, 1)
                : 0;

            // Cross-reference with invoices for paid/pending breakdown
            var invoices = await _context.Invoices.ToListAsync();
            var paidRevenue = invoices
                .Where(x => x.Status == InvoiceManagement.Models.PaymentStatus.Paid)
                .Sum(x => x.TotalAmount);
            var pendingRevenue = invoices
                .Where(x => x.Status == InvoiceManagement.Models.PaymentStatus.Pending ||
                            x.Status == InvoiceManagement.Models.PaymentStatus.PartiallyPaid)
                .Sum(x => x.TotalAmount);

            return new RevenueSummaryDto
            {
                TotalRevenue     = totalRevenue,
                TotalShipments   = shipmentCount,
                AverageRevenue   = shipmentCount == 0 ? 0 : totalRevenue / shipmentCount,
                ThisMonthRevenue = thisMonthRevenue,
                LastMonthRevenue = lastMonthRevenue,
                GrowthPct        = growthPct,
                PaidRevenue      = paidRevenue,
                PendingRevenue   = pendingRevenue
            };
        }

        public async Task<List<FlightRevenueDto>> GetFlightRevenueAsync()
        {
            // Load in memory to safely handle nulls (original crashed on x.Pricing == null)
            var bookings = await _context.Bookings
                .Include(x => x.Flight)
                .Include(x => x.Pricing)
                .Where(x => x.FlightId != null && x.Flight != null)
                .ToListAsync();

            return bookings
                .GroupBy(x => x.Flight!)
                .Select(g => new FlightRevenueDto
                {
                    FlightNumber  = g.Key.FlightNumber,
                    Origin        = g.Key.Origin,
                    Destination   = g.Key.Destination,
                    Revenue       = g.Sum(b => b.Pricing?.TotalAmount ?? 0),
                    ShipmentCount = g.Count(),
                    AverageRevenuePerShipment = g.Count() > 0
                        ? Math.Round(g.Sum(b => b.Pricing?.TotalAmount ?? 0) / g.Count(), 2)
                        : 0
                })
                .OrderByDescending(x => x.Revenue)
                .ToList();
        }

        public async Task<List<CargoProfitabilityDto>> GetCargoProfitabilityAsync()
        {
            var bookings = await _context.Bookings
                .Include(x => x.Pricing)
                .Where(x => x.BookingStatus != BookingStatus.Cancelled)
                .ToListAsync();

            return bookings.Select(x =>
            {
                decimal revenue       = x.Pricing?.TotalAmount ?? 0;
                decimal estimatedCost = x.Weight * 50; // operational cost baseline
                decimal profit        = revenue - estimatedCost;

                return new CargoProfitabilityDto
                {
                    AWBNumber     = x.AWBNumber,
                    CustomerName  = x.CustomerName,
                    Weight        = x.Weight,
                    Revenue       = revenue,
                    EstimatedCost = estimatedCost,
                    Profit        = profit,
                    MarginPct     = revenue > 0 ? Math.Round(profit / revenue * 100, 1) : 0
                };
            })
            .OrderByDescending(x => x.Profit)
            .ToList();
        }

        public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int year)
        {
            var pricings = await _context.Pricings
                .Where(x => x.CreatedAt.Year == year)
                .ToListAsync();

            return pricings
                .GroupBy(x => x.CreatedAt.Month)
                .Select(g => new MonthlyRevenueDto
                {
                    Year          = year,
                    Month         = g.Key,
                    MonthName     = new DateTime(year, g.Key, 1).ToString("MMMM"),
                    Revenue       = g.Sum(x => x.TotalAmount),
                    ShipmentCount = g.Count()
                })
                .OrderBy(x => x.Month)
                .ToList();
        }
    }
}
