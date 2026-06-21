using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.Dashboard.DTOs;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Dashboard.Repository
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var today = DateTime.UtcNow.Date;

            // ── Booking counts ────────────────────────────────────
            var totalBookings   = await _context.Bookings.CountAsync();
            var todayBookings   = await _context.Bookings
                .CountAsync(x => x.BookingDate.Date == today);
            var pendingBookings = await _context.Bookings
                .CountAsync(x => x.BookingStatus == BookingStatus.Pending);

            // ── Flight counts ─────────────────────────────────────
            var totalFlights  = await _context.Flights.CountAsync();
            var activeFlights = await _context.Flights
                .CountAsync(x =>
                    x.Status == FlightStatus.Scheduled ||
                    x.Status == FlightStatus.Boarding  ||
                    x.Status == FlightStatus.Departed  ||
                    x.Status == FlightStatus.InFlight);

            // ── ULD / Warehouse counts ─────────────────────────────
            var totalULDs       = await _context.ULDs.CountAsync();
            var warehouseCount  = await _context.WarehouseCargos.CountAsync();

            // ── Invoices ───────────────────────────────────────────
            var pendingInvoices = await _context.Invoices
                .CountAsync(x =>
                    x.Status == PaymentStatus.Pending ||
                    x.Status == PaymentStatus.PartiallyPaid);

            // ── Revenue ────────────────────────────────────────────
            var revenue = await _context.Bookings.SumAsync(x => x.ShippingCost);
            var todayRevenue = await _context.Bookings
                .Where(x => x.BookingDate.Date == today)
                .SumAsync(x => x.ShippingCost);

            // ── Flight utilization (capacity must join Aircraft — load in memory) ──
            var flightCapacityData = await _context.Flights
                .Where(x => x.Status != FlightStatus.Cancelled)
                .Include(x => x.Aircraft)
                .Select(x => new { x.RemainingCapacity, AircraftCapacity = x.Aircraft.CargoCapacity })
                .ToListAsync();

            decimal totalCapacity     = flightCapacityData.Sum(x => x.AircraftCapacity);
            decimal remainingCapacity = flightCapacityData.Sum(x => x.RemainingCapacity);

            decimal flightUtilization = totalCapacity > 0
                ? Math.Round((totalCapacity - remainingCapacity) / totalCapacity * 100, 2)
                : 0;

            // ── ULD utilization ────────────────────────────────────
            var totalULDCapacity = await _context.ULDs.SumAsync(x => x.MaxWeight);
            var currentULDWeight = await _context.ULDs.SumAsync(x => x.CurrentWeight);

            decimal uldUtilization = totalULDCapacity > 0
                ? Math.Round(currentULDWeight / totalULDCapacity * 100, 2)
                : 0;

            // ── Shipment status breakdown ───────────────────────────
            var shipmentSummary = await _context.Bookings
                .GroupBy(x => x.BookingStatus)
                .Select(g => new ShipmentStatusCountDto
                {
                    Status = g.Key.ToString(),
                    Count  = g.Count()
                })
                .ToListAsync();

            // ── Recent bookings ──────────────────────────────────
            var recentBookings = await _context.Bookings
                .Include(x => x.Flight)
                .OrderByDescending(x => x.BookingDate)
                .Take(10)
                .Select(x => new RecentBookingDto
                {
                    Id           = x.Id,
                    AWBNumber    = x.AWBNumber,
                    CustomerName = x.CustomerName,
                    Origin       = x.Origin,
                    Destination  = x.Destination,
                    Weight       = x.Weight,
                    Status       = x.BookingStatus.ToString(),
                    BookingDate  = x.BookingDate
                })
                .ToListAsync();

            return new DashboardDto
            {
                TotalBookings       = totalBookings,
                TodayBookings       = todayBookings,
                PendingBookings     = pendingBookings,
                TotalFlights        = totalFlights,
                ActiveFlights       = activeFlights,
                TotalULDs           = totalULDs,
                WarehouseCargoCount = warehouseCount,
                PendingInvoices     = pendingInvoices,
                FlightUtilization   = flightUtilization,
                ULDUtilization      = uldUtilization,
                Revenue             = revenue,
                TodayRevenue        = todayRevenue,
                ShipmentSummary     = shipmentSummary,
                RecentBookings      = recentBookings
            };
        }
    }
}
