using CargoManagementSystem.API.Modules.InvoiceManagement.DTOs;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;

namespace CargoManagementSystem.API.Modules.InvoiceManagement.Repository
{
    public interface IInvoiceRepository
    {
        Task<Invoice?> GetByIdAsync(int id);
        Task<Invoice?> GetByBookingIdAsync(int bookingId);
        Task<Invoice?> GetByNumberAsync(string invoiceNumber);
        Task<List<Invoice>> GetAllAsync(PaymentStatus? status = null);
        Task<List<BillingHistoryDto>> GetBillingHistoryAsync(int customerId);
        Task<InvoiceSummaryDto> GetSummaryAsync();
        Task AddAsync(Invoice invoice);
        Task SaveChangesAsync();
    }
}
