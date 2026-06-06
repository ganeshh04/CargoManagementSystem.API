using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.DTOs;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;

namespace CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Repository
{
    public interface ILoadingZoneRepository
    {
        Task<AircraftLoadingZone?> GetByIdAsync(int id);
        Task<AircraftLoadingZone?> GetByFlightAndZoneAsync(int flightId, ZoneType zone);
        Task<List<AircraftLoadingZone>> GetByFlightAsync(int flightId);
        Task<List<AircraftLoadingZone>> GetAllAsync();
        Task AddAsync(AircraftLoadingZone zone);
        Task SaveChangesAsync();
    }
}
