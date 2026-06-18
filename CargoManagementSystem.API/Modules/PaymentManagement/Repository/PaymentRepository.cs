using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.PaymentManagement.DTOs;
using CargoManagementSystem.API.Modules.PaymentManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.PaymentManagement.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Payment?> GetByIdAsync(int id)
        {
            return await _context.Payments
                .Include(x => x.Invoice)
                    .ThenInclude(i => i.Booking)
                        .ThenInclude(b => b.Customer)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Payment>> GetByInvoiceIdAsync(int invoiceId)
        {
            return await _context.Payments
                .Include(x => x.Invoice)
                .Where(x => x.InvoiceId == invoiceId)
                .OrderByDescending(x => x.PaidAt)
                .ToListAsync();
        }

        public async Task<List<Payment>> GetAllAsync()
        {
            return await _context.Payments
                .Include(x => x.Invoice)
                    .ThenInclude(i => i.Booking)
                .OrderByDescending(x => x.PaidAt)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalPaidForInvoiceAsync(int invoiceId)
        {
            return await _context.Payments
                .Where(x => x.InvoiceId == invoiceId)
                .SumAsync(x => x.Amount);
        }

        public async Task<PaymentSummaryDto> GetSummaryAsync()
        {
            var payments = await _context.Payments.ToListAsync();

            decimal Sum(PaymentMethod m) =>
                payments.Where(x => x.Method == m).Sum(x => x.Amount);

            return new PaymentSummaryDto
            {
                TotalPayments       = payments.Count,
                TotalCollected       = payments.Sum(x => x.Amount),
                CashTotal             = Sum(PaymentMethod.Cash),
                BankTransferTotal     = Sum(PaymentMethod.BankTransfer),
                CreditCardTotal       = Sum(PaymentMethod.CreditCard),
                ChequeTotal           = Sum(PaymentMethod.Cheque),
                OnlinePaymentTotal    = Sum(PaymentMethod.OnlinePayment),
                CreditAccountTotal    = Sum(PaymentMethod.CreditAccount)
            };
        }

        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
