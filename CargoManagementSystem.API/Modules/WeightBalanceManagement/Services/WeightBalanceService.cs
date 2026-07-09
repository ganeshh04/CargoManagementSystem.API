using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.WeightBalanceManagement.DTOs;
using CargoManagementSystem.API.Modules.WeightBalanceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.WeightBalanceManagement.Services
{
    public class WeightBalanceService
    {
        private readonly AppDbContext _context;

        public WeightBalanceService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<LoadSheetDto>
        GenerateLoadSheet(
        int flightId)
        {
            var flight =
            await _context.Flights
            .Include(x => x.ULDs)
            .ThenInclude(
                x => x.AircraftLoadingZones)
            .FirstOrDefaultAsync(
            x => x.Id == flightId);

            if (flight == null)
            {
                throw new Exception(
                "Flight not found");
            }

            decimal zoneA =
            flight.ULDs
            .Where(x =>
            x.AircraftLoadingZones != null &&
            x.AircraftLoadingZones.Zone.ToString() == "ZoneA")
            /*x.AircraftLoadingZones
            .Zone.ToString() == "ZoneA")*/
            .Sum(x => x.CurrentWeight);

            decimal zoneB =
            flight.ULDs
            .Where(x =>
            x.AircraftLoadingZones
            .Zone.ToString() == "ZoneB")
            .Sum(x => x.CurrentWeight);

            decimal zoneC =
            flight.ULDs
            .Where(x =>
            x.AircraftLoadingZones
            .Zone.ToString() == "ZoneC")
            .Sum(x => x.CurrentWeight);

            decimal total =
            zoneA +
            zoneB +
            zoneC;

            bool balanced =
            ValidateBalance(
            zoneA,
            zoneB,
            zoneC);

            var wb =
            new WeightBalance
            {
                FlightId = flightId,

                ZoneAWeight =
                zoneA,

                ZoneBWeight =
                zoneB,

                ZoneCWeight =
                zoneC,

                TotalWeight =
                total,

                IsBalanced =
                balanced,

                FlightReady =
                balanced
            };

            _context.WeightBalances
            .Add(wb);

            await _context
            .SaveChangesAsync();

            return new LoadSheetDto
            {
                FlightNumber =
                flight.FlightNumber,

                ZoneAWeight =
                zoneA,

                ZoneBWeight =
                zoneB,

                ZoneCWeight =
                zoneC,

                TotalWeight =
                total,

                FlightReady =
                balanced
            };
        }

        private bool ValidateBalance(
        decimal a,
        decimal b,
        decimal c)
        {
            decimal maxDiff = 1000;

            return
            Math.Abs(a - b)
            <= maxDiff
            &&
            Math.Abs(b - c)
            <= maxDiff;
        }
    }
}