using CargoManagementSystem.API.Modules.AirportMaster.DTOs;
using CargoManagementSystem.API.Modules.AirportMaster.Models;

namespace CargoManagementSystem.API.Modules.AirportMaster.Repository
{
    public interface IAirportRepository
    {
        Task<Airport?> GetByIdAsync(int id);
        Task<Airport?> GetByCodeAsync(string airportCode);
        Task<List<Airport>> GetAllAsync(
            bool? isActive = null,
            string? country = null,
            bool? hasCargoFacility = null);
        Task<AirportSummaryDto> GetSummaryAsync();
        Task AddAsync(Airport airport);
        Task SaveChangesAsync();
    }
}
