using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules
.AircraftLoadingZoneManagement.DTOs;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules
.AircraftLoadingZoneManagement.Services
{
    public class
    AircraftLoadingZoneService
    {
        private readonly
        AppDbContext _context;

        public
        AircraftLoadingZoneService(
        AppDbContext context)
        {
            _context = context;
        }

        public async Task<string>
        Assign(
        AssignZoneDto request)
        {
            var uld =
            await _context.ULDs
            .FirstOrDefaultAsync(
            x => x.Id ==
            request.ULDId);

            var zone =
            await _context
            .AircraftLoadingZones
            .FirstOrDefaultAsync(
            x => x.Id ==
            request.ZoneId);

            if (uld == null ||
               zone == null)
            {
                return
                "Not found";
            }

            if (
            zone.CurrentWeight
            +
            uld.CurrentWeight
            >
            zone.MaxWeight)
            {
                return
                "Zone overloaded";
            }

            uld
            .AircraftLoadingZoneId
            = zone.Id;

            zone.CurrentWeight
            +=
            uld.CurrentWeight;

            await _context
            .SaveChangesAsync();

            return
            "Assigned";
        }

       

public async Task<AircraftLoadingZone>
CreateZone(
CreateZoneDto request)
    {
        var flight =
        await _context.Flights
        .FirstOrDefaultAsync(
        x => x.Id ==
        request.FlightId);

        if (flight == null)
        {
            throw new Exception(
            "Flight not found");
        }

        bool exists =
        await _context
        .AircraftLoadingZones
        .AnyAsync(
        x =>
        x.FlightId ==
        request.FlightId
        &&
        x.Zone ==
        request.Zone);

        if (exists)
        {
            throw new Exception(
            "Zone already exists");
        }

        var zone =
        new AircraftLoadingZone
        {
            FlightId =
            request.FlightId,

            Zone =
            request.Zone,

            MaxWeight =
            request.MaxWeight,

            CurrentWeight = 0
        };

        _context
        .AircraftLoadingZones
        .Add(zone);

        await _context
        .SaveChangesAsync();

        return zone;
    }
}
}