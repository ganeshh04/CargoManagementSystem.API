namespace CargoManagementSystem.API.Modules.FlightManagement.DTOs
{
    public class CreateAircraftDto
    {
        public string AircraftCode { get; set; }

        public string AircraftName { get; set; }

        public decimal CargoCapacity { get; set; }
    }
}