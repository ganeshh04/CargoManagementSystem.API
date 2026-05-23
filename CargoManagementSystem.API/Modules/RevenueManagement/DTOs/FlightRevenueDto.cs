namespace CargoManagementSystem.API.Modules.RevenueManagement.DTOs
{
    public class FlightRevenueDto
    {
        public string FlightNumber { get; set; }

        public decimal Revenue { get; set; }

        public int ShipmentCount { get; set; }
    }
}