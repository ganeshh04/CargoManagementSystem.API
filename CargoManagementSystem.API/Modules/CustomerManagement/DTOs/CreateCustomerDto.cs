namespace CargoManagementSystem.API
.Modules.CustomerManagement.DTOs
{
    public class CreateCustomerDto
    {
        public string CustomerName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public decimal CreditLimit { get; set; }

        public string BillingAccountNo
        { get; set; }
    }
}