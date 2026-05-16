using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.FlightManagement.DTOs;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.FlightManagement.Services
{
    public class FlightService
    {
        private readonly AppDbContext _context;

        public FlightService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Flight>
        CreateFlight(CreateFlightDto request)
        {

            var aircraft =
            await _context.Aircrafts
            .FirstAsync(
              x => x.Id == request.AircraftId);

            var flight = new Flight
            {

                FlightNumber =
                    request.FlightNumber,

                Origin = request.Origin,

                Destination = request.Destination,

                DepartureTime = request.DepartureTime,

                ArrivalTime = request.ArrivalTime,

                AircraftId = request.AircraftId,

                RemainingCapacity = aircraft.CargoCapacity
            };

            _context.Flights.Add(flight);

            await _context.SaveChangesAsync();

            return flight;
        }

        public async Task<List<Flight>>
        GetFlights()
        {
            return await _context.Flights
                .Include(x => x.Aircraft)
                .Include(x => x.Bookings)
                .ToListAsync();
        }
    }
}