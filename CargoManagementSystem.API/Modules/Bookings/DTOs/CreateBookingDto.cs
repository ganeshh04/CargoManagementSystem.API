namespace CargoManagementSystem.API.Modules.Bookings.DTOs
{
    public class CreateBookingDto
    {
        public string CustomerName { get; set; }
        public int CustomerId { get; set; }

        public string Origin { get; set; }

        public string Destination { get; set; }

        public decimal Weight { get; set; }

        public decimal ShippingCost { get; set; }
    }
}
