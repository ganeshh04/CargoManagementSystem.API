namespace CargoManagementSystem.API
.Modules.CustomerManagement.DTOs
{
    public class CustomerShipmentDto
    {
        public string AWBNumber { get; set; }

        public string Origin { get; set; }

        public string Destination { get; set; }

        public decimal Weight { get; set; }

        public string Status { get; set; }
    }
}