namespace CargoManagementSystem.API.Modules.Dashboard.DTOs
{
    public class ShipmentStatusCountDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class RecentBookingDto
    {
        public int Id { get; set; }
        public string AWBNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
    }

    public class DashboardDto
    {
        // Core counts
        public int TotalBookings { get; set; }
        public int TodayBookings { get; set; }
        public int PendingBookings { get; set; }
        public int TotalFlights { get; set; }
        public int ActiveFlights { get; set; }
        public int TotalULDs { get; set; }
        public int WarehouseCargoCount { get; set; }
        public int PendingInvoices { get; set; }

        // Utilization
        public decimal FlightUtilization { get; set; }
        public decimal ULDUtilization { get; set; }

        // Revenue
        public decimal Revenue { get; set; }
        public decimal TodayRevenue { get; set; }

        // Breakdown + recent activity
        public List<ShipmentStatusCountDto> ShipmentSummary { get; set; } = new();
        public List<RecentBookingDto> RecentBookings { get; set; } = new();
    }
}
