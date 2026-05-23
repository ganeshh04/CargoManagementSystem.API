namespace CargoManagementSystem.API.Modules.AirportMaster.Models
{
    public class Airport
    {
        public int Id { get; set; }

        // DEL, BOM, LHR
        public string AirportCode { get; set; }
            = string.Empty;

        public string AirportName { get; set; }
            = string.Empty;

        public string City { get; set; }
            = string.Empty;

        public string Country { get; set; }
            = string.Empty;

        // Asia/Kolkata, Europe/London
        public string TimeZone { get; set; }
            = string.Empty;

        public bool IsActive { get; set; }
            = true;
    }
}