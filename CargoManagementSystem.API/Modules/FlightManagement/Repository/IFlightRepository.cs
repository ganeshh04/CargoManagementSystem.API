using CargoManagementSystem.API.Modules.FlightManagement.DTOs;
using CargoManagementSystem.API.Modules.FlightManagement.Models;

namespace CargoManagementSystem.API.Modules.FlightManagement.Repository
{
    public interface IFlightRepository
    {
        Task<Flight?> GetByIdAsync(int id);
        Task<Flight?> GetByFlightNumberAsync(string flightNumber, DateTime date);
        Task<List<Flight>> GetAllAsync(
            FlightStatus? status = null,
            string? origin = null,
            string? destination = null,
            DateTime? date = null);
        Task<FlightCapacityDto> GetCapacityAsync(int flightId);
        Task<FlightSummaryDto> GetSummaryAsync();
        Task AddAsync(Flight flight);
        Task SaveChangesAsync();
    }
}
