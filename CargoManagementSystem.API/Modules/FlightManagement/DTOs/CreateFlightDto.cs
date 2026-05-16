namespace CargoManagementSystem.API.Modules.FlightManagement.DTOs
{
    public class CreateFlightDto
    {
        public string FlightNumber { get; set; }

        public string Origin { get; set; }

        public string Destination { get; set; }

        public DateTime DepartureTime { get; set; }

        public DateTime ArrivalTime { get; set; }

        public int AircraftId { get; set; }
    }
}