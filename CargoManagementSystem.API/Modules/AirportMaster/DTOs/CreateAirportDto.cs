namespace CargoManagementSystem.API.Modules.AirportMaster.DTOs
{
    public class CreateAirportDto
    {
        public string AirportCode { get; set; }

        public string AirportName { get; set; }

        public string City { get; set; }

        public string Country { get; set; }

        public string TimeZone { get; set; }
    }
}