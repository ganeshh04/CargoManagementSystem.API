using CargoManagementSystem.API.Modules.FlightPlanner.Models;

namespace CargoManagementSystem.API.Modules.FlightPlanner.Repository
{
    public interface IFlightPlanRepository
    {
        Task<FlightPlan?> GetByIdAsync(int id);
        Task<FlightPlan?> GetByFlightIdAsync(int flightId);
        Task<List<FlightPlan>> GetAllAsync(bool? isFinalized = null);
        Task AddAsync(FlightPlan plan);
        Task SaveChangesAsync();
    }
}
