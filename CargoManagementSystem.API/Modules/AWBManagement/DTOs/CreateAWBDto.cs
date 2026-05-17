namespace CargoManagementSystem.API.Modules.AWBManagement.DTOs
{
    public class CreateAWBDto
    {
        public int BookingId { get; set; }

        public string ShipperName { get; set; }

        public string ShipperAddress { get; set; }

        public string ShipperPhone { get; set; }

        public string ConsigneeName { get; set; }

        public string ConsigneeAddress { get; set; }

        public string ConsigneePhone { get; set; }
    }
}