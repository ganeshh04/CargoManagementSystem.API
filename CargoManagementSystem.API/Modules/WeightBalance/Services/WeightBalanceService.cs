using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.WeightBalance.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.WeightBalance.Services
{
    public class WeightBalanceService
    {
        private readonly AppDbContext _context;

        public WeightBalanceService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<string>
        AssignULD(
            AssignULDZoneDto request)
        {
            var uld =
                await _context.ULDs
                .FirstOrDefaultAsync(
                x => x.Id ==
                request.ULDId);

            var zone =
                await _context
                .AircraftZones
                .FirstOrDefaultAsync(
                x => x.Id ==
                request.ZoneId);

            if (uld == null ||
               zone == null)
            {
                return "Not found";
            }

            if (
                zone.CurrentWeight +
                uld.CurrentWeight >
                zone.MaxWeight)
            {
                return
                "Zone overloaded";
            }

            uld.AircraftZoneId =
                zone.Id;

            zone.CurrentWeight +=
                uld.CurrentWeight;

            await _context
                .SaveChangesAsync();

            return
                "ULD assigned";
        }

        public async Task<BalanceResultDto>
        CalculateBalance(
            int flightId)
        {
            var zones =
                await _context
                .AircraftZones
                .Where(
                x => x.FlightId ==
                flightId)
                .ToListAsync();

            var front =
                zones
                .Where(
                x => x.ZoneName == "Front")
                .Sum(
                x => x.CurrentWeight);

            var middle =
                zones
                .Where(
                x => x.ZoneName == "Middle")
                .Sum(
                x => x.CurrentWeight);

            var rear =
                zones
                .Where(
                x => x.ZoneName == "Rear")
                .Sum(
                x => x.CurrentWeight);

            bool balanced =
                Math.Abs(
                front - rear)
                <= 1000;

            return new BalanceResultDto
            {
                FrontWeight = front,
                MiddleWeight = middle,
                RearWeight = rear,
                IsBalanced =
                    balanced,

                Message =
                balanced
                ? "Flight Balanced"
                : "Rebalance Required"
            };
        }
    }
}