namespace CargoManagementSystem.API.Modules.InvoiceManagement.DTOs
{
    public class BillingHistoryDto
    {
        public string InvoiceNumber
        { get; set; }

        public decimal Amount
        { get; set; }

        public string PaymentStatus
        { get; set; }

        public DateTime InvoiceDate
        { get; set; }
    }
}