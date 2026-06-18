namespace CargoManagementSystem.API.Modules.RevenueManagement.DTOs
{
    // ── RESPONSE DTOs ─────────────────────────────────────────────

    public class RevenueSummaryDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalShipments { get; set; }
        public decimal AverageRevenue { get; set; }

        public decimal ThisMonthRevenue { get; set; }
        public decimal LastMonthRevenue { get; set; }
        public decimal GrowthPct { get; set; }

        public decimal PaidRevenue { get; set; }
        public decimal PendingRevenue { get; set; }
    }

    public class FlightRevenueDto
    {
        public string FlightNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int ShipmentCount { get; set; }
        public decimal AverageRevenuePerShipment { get; set; }
    }

    public class CargoProfitabilityDto
    {
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public decimal Revenue { get; set; }
        public decimal EstimatedCost { get; set; }
        public decimal Profit { get; set; }
        public decimal MarginPct { get; set; }
    }

    public class MonthlyRevenueDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int ShipmentCount { get; set; }
    }
}
