using CargoManagementSystem.API.Modules.PaymentManagement.DTOs;
using CargoManagementSystem.API.Modules.PaymentManagement.Models;

namespace CargoManagementSystem.API.Modules.PaymentManagement.Repository
{
    public interface IPaymentRepository
    {
        Task<Payment?> GetByIdAsync(int id);
        Task<List<Payment>> GetByInvoiceIdAsync(int invoiceId);
        Task<List<Payment>> GetAllAsync();
        Task<decimal> GetTotalPaidForInvoiceAsync(int invoiceId);
        Task<PaymentSummaryDto> GetSummaryAsync();
        Task AddAsync(Payment payment);
        Task SaveChangesAsync();
    }
}
