namespace CargoManagementSystem.API.Modules.RevenueManagement.DTOs
{
    public class RevenueSummaryDto
    {
        public decimal TotalRevenue { get; set; }

        public int TotalShipments { get; set; }

        public decimal AverageRevenue { get; set; }
    }
}