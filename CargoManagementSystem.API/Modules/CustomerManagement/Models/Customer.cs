using CargoManagementSystem.API.Modules.Bookings.Models;

namespace CargoManagementSystem.API.Modules.CustomerManagement.Models
{
    public class Customer
    {
        public int Id { get; set; }

        public string CustomerCode { get; set; }
            = string.Empty;

        public string CustomerName { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string Phone { get; set; }
            = string.Empty;

        public string Address { get; set; }
            = string.Empty;

        // Credit account limit
        public decimal CreditLimit { get; set; }

        public decimal CurrentOutstanding
        { get; set; }

        // Billing account
        public string BillingAccountNo
        { get; set; }
            = string.Empty;

        public bool IsActive { get; set; }
            = true;

        // Shipment history
        public ICollection<Booking>
            Bookings
        { get; set; }
            = new List<Booking>();
    }
}