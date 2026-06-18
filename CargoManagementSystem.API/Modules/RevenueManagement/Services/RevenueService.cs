using CargoManagementSystem.API.Modules.RevenueManagement.DTOs;
using CargoManagementSystem.API.Modules.RevenueManagement.Repository;

namespace CargoManagementSystem.API.Modules.RevenueManagement.Services
{
    public class RevenueService
    {
        private readonly IRevenueRepository _repo;
        private readonly ILogger<RevenueService> _logger;

        public RevenueService(
            IRevenueRepository repo,
            ILogger<RevenueService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<RevenueSummaryDto> GetRevenueSummary()
        {
            return await _repo.GetRevenueSummaryAsync();
        }

        public async Task<List<FlightRevenueDto>> GetFlightRevenue()
        {
            return await _repo.GetFlightRevenueAsync();
        }

        public async Task<List<CargoProfitabilityDto>> GetCargoProfitability()
        {
            return await _repo.GetCargoProfitabilityAsync();
        }

        public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenue(int year)
        {
            if (year < 2000 || year > DateTime.UtcNow.Year + 1)
                year = DateTime.UtcNow.Year;

            return await _repo.GetMonthlyRevenueAsync(year);
        }
    }
}
