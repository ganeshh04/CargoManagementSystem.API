namespace CargoManagementSystem.API.Modules.Dashboard.DTOs
{
    public class DashboardDto
    {
        public int TotalBookings { get; set; }

        public int TotalFlights { get; set; }

        public int TotalULDs { get; set; }

        public int WarehouseCargoCount { get; set; }

        public decimal FlightUtilization { get; set; }

        public decimal ULDUtilization { get; set; }

        public object ShipmentSummary { get; set; }

        public decimal Revenue { get; set; }
    }
}