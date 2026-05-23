using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Dashboard.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Dashboard.Services
{
    public class DashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto>
        GetDashboard()
        {
            var totalBookings =
                await _context.Bookings
                .CountAsync();

            var totalFlights =
                await _context.Flights
                .CountAsync();

            var totalULDs =
                await _context.ULDs
                .CountAsync();

            var warehouseCount =
                await _context
                .WarehouseCargos
                .CountAsync();

            var revenue =
                await _context.Bookings
                .SumAsync(
                x => x.ShippingCost);

            var totalCapacity =
                await _context.Flights
                .SumAsync(
                x => x.Aircraft
                .CargoCapacity);

            var remainingCapacity =
                await _context.Flights
                .SumAsync(
                x => x.RemainingCapacity);

            decimal flightUtilization = 0;

            if (totalCapacity > 0)
            {
                flightUtilization =
                ((totalCapacity -
                remainingCapacity)
                / totalCapacity)
                * 100;
            }

            var totalULDCapacity =
                await _context.ULDs
                .SumAsync(
                x => x.MaxWeight);

            var currentULDWeight =
                await _context.ULDs
                .SumAsync(
                x => x.CurrentWeight);

            decimal uldUtilization = 0;

            if (totalULDCapacity > 0)
            {
                uldUtilization =
                (currentULDWeight /
                totalULDCapacity)
                * 100;
            }

            var shipmentSummary =
                await _context.Bookings

                .GroupBy(
                x => x.BookingStatus)  

                .Select(x => new
                {
                    Status = x.Key,

                    Count = x.Count()
                })
                .ToListAsync();

            return new DashboardDto
            {
                TotalBookings =
                    totalBookings,

                TotalFlights =
                    totalFlights,

                TotalULDs =
                    totalULDs,

                WarehouseCargoCount =
                    warehouseCount,

                FlightUtilization =
                    Math.Round(
                    flightUtilization, 2),

                ULDUtilization =
                    Math.Round(
                    uldUtilization, 2),

                ShipmentSummary =
                    shipmentSummary,

                Revenue = revenue
            };
        }
    }
}