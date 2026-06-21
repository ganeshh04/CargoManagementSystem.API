using CargoManagementSystem.API.Modules.Dashboard.DTOs;

namespace CargoManagementSystem.API.Modules.Dashboard.Repository
{
    public interface IDashboardRepository
    {
        Task<DashboardDto> GetDashboardAsync();
    }
}
