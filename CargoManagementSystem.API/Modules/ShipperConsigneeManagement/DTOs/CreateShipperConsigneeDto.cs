namespace CargoManagementSystem.API.Modules
.ShipperConsigneeManagement.DTOs
{
    public class CreateShipperConsigneeDto
    {
        public int BookingId { get; set; }

        public string ShipperName { get; set; }

        public string ShipperAddress { get; set; }

        public string ShipperPhone { get; set; }

        public string ShipperEmail { get; set; }

        public string ConsigneeName { get; set; }

        public string ConsigneeAddress { get; set; }

        public string ConsigneePhone { get; set; }

        public string ConsigneeEmail { get; set; }
    }
}