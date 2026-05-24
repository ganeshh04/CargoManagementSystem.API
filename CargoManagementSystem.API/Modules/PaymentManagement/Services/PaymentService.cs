using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;
using CargoManagementSystem.API.Modules.PaymentManagement.DTOs;
using CargoManagementSystem.API.Modules.PaymentManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.PaymentManagement.Services
{
    public class PaymentService
    {
        private readonly AppDbContext
            _context;

        public PaymentService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Payment>
        ProcessPayment(
            PaymentDto request)
        {
            var invoice =
            await _context.Invoices

            .Include(
            x => x.Booking)

            .ThenInclude(
            x => x.Customer)

            .FirstOrDefaultAsync(
            x => x.Id ==
            request.InvoiceId);

            if (invoice == null)
            {
                throw new Exception(
                "Invoice not found");
            }

            if (request.Method ==
               PaymentMethod
               .CreditAccount)
            {
                invoice
                .Booking
                .Customer
                .CurrentOutstanding
                += request.Amount;
            }

            var payment =
            new Payment
            {
                InvoiceId =
                invoice.Id,

                Amount =
                request.Amount,

                Method =
                request.Method,

                TransactionId =
                "TXN-" +
                Guid.NewGuid()
            };

            invoice.Status =
                PaymentStatus.Paid;

            _context.Payments
            .Add(payment);

            await _context
            .SaveChangesAsync();

            return payment;
        }
    }
}