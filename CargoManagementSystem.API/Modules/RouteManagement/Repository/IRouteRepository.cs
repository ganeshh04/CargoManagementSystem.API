using CargoManagementSystem.API.Modules.RouteManagement.DTOs;
using CargoManagementSystem.API.Modules.RouteManagement.Models;

namespace CargoManagementSystem.API.Modules.RouteManagement.Repository
{
    public interface IRouteRepository
    {
        Task<CargoRoute?> GetByIdAsync(int id);
        Task<CargoRoute?> GetByOriginDestinationAsync(string origin, string destination);
        Task<List<CargoRoute>> GetAllAsync(bool? isActive = null);
        Task<List<CargoRoute>> SearchAsync(string origin, string destination);
        Task<RouteSummaryDto> GetSummaryAsync();
        Task AddAsync(CargoRoute route);
        Task SaveChangesAsync();
    }
}
