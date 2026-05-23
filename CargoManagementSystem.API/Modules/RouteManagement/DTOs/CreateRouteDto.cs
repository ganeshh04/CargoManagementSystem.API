namespace CargoManagementSystem.API.Modules.RouteManagement.DTOs
{
    public class CreateRouteDto
    {
        public string Origin { get; set; }

        public string Destination { get; set; }

        public string TransitRoute1 { get; set; }

        public string TransitRoute2 { get; set; }

        public decimal DistanceKm { get; set; }
    }
}