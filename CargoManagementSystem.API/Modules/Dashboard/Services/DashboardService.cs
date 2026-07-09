using CargoManagementSystem.API.Modules.Dashboard.DTOs;
using CargoManagementSystem.API.Modules.Dashboard.Repository;

namespace CargoManagementSystem.API.Modules.Dashboard.Services
{
    public class DashboardService
    {
        private readonly IDashboardRepository _repo;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(
            IDashboardRepository repo,
            ILogger<DashboardService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<DashboardDto> GetDashboard()
        {
            var dashboard = await _repo.GetDashboardAsync();

            _logger.LogInformation(
                "Dashboard loaded: {Bookings} bookings, {Flights} flights, " +
                "{FlightUtil}% flight utilization, {ULDUtil}% ULD utilization",
                dashboard.TotalBookings, dashboard.TotalFlights,
                dashboard.FlightUtilization, dashboard.ULDUtilization);

            return dashboard;
        }
    }
}
