using CargoManagementSystem.API.Modules.RevenueManagement.DTOs;

namespace CargoManagementSystem.API.Modules.RevenueManagement.Repository
{
    public interface IRevenueRepository
    {
        Task<RevenueSummaryDto> GetRevenueSummaryAsync();
        Task<List<FlightRevenueDto>> GetFlightRevenueAsync();
        Task<List<CargoProfitabilityDto>> GetCargoProfitabilityAsync();
        Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int year);
    }
}
