namespace CargoManagementSystem.API.Modules.RouteManagement.Models
{
    public class CargoRoute
    {
        public int Id { get; set; }

        public string Origin { get; set; }
            = string.Empty;

        public string Destination { get; set; }
            = string.Empty;

        public string TransitRoute1 { get; set; }
            = string.Empty;

        public string TransitRoute2 { get; set; }
            = string.Empty;

        public string FlightPath { get; set; }
            = string.Empty;

        public decimal DistanceKm { get; set; }

        public bool IsActive { get; set; }
            = true;
    }
}