using CargoManagementSystem.API.Modules.AircraftMaster.DTOs;
using CargoManagementSystem.API.Modules.AircraftMaster.Models;

namespace CargoManagementSystem.API.Modules.AircraftMaster.Repository
{
    public interface IAircraftRepository
    {
        Task<Aircraft?> GetByIdAsync(int id);
        Task<Aircraft?> GetByRegistrationAsync(string registrationNumber);
        Task<List<Aircraft>> GetAllAsync(bool? isActive = null, string? aircraftType = null);
        Task<AircraftSummaryDto> GetSummaryAsync();
        Task AddAsync(Aircraft aircraft);
        Task SaveChangesAsync();
    }
}
