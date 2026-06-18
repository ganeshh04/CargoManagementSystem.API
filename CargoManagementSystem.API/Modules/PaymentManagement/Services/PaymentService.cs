using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;
using CargoManagementSystem.API.Modules.PaymentManagement.DTOs;
using CargoManagementSystem.API.Modules.PaymentManagement.Models;
using CargoManagementSystem.API.Modules.PaymentManagement.Repository;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.PaymentManagement.Services
{
    public class PaymentService
    {
        private readonly IPaymentRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(
            IPaymentRepository repo,
            AppDbContext context,
            ILogger<PaymentService> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ── PROCESS PAYMENT ───────────────────────────────────────

        public async Task<PaymentResponseDto> ProcessPayment(PaymentDto dto)
        {
            // Validate
            if (dto.Amount <= 0)
                throw new ValidationException("Payment amount must be greater than 0.");

            // Load invoice with booking + customer
            var invoice = await _context.Invoices
                .Include(x => x.Booking)
                    .ThenInclude(b => b.Customer)
                .FirstOrDefaultAsync(x => x.Id == dto.InvoiceId)
                ?? throw new NotFoundException("Invoice", dto.InvoiceId);

            if (invoice.Status == PaymentStatus.Cancelled)
                throw new BusinessException(
                    $"Cannot pay a cancelled invoice {invoice.InvoiceNumber}.");

            if (invoice.Status == PaymentStatus.Paid)
                throw new ConflictException(
                    $"Invoice {invoice.InvoiceNumber} is already fully paid.");

            // Check payment doesn't exceed outstanding balance
            decimal alreadyPaid = await _repo.GetTotalPaidForInvoiceAsync(dto.InvoiceId);
            decimal outstanding = invoice.TotalAmount - alreadyPaid;

            if (dto.Amount > outstanding)
                throw new BusinessException(
                    $"Payment amount ({dto.Amount:N2}) exceeds outstanding balance " +
                    $"({outstanding:N2}) for invoice {invoice.InvoiceNumber}.");

            // CreditAccount payments add to customer's outstanding balance
            if (dto.Method == PaymentMethod.CreditAccount)
            {
                if (invoice.Booking?.Customer == null)
                    throw new BusinessException(
                        "Cannot use credit account — no customer linked to this booking.");

                var customer = invoice.Booking.Customer;
                if (customer.CurrentOutstanding + dto.Amount > customer.CreditLimit)
                    throw new BusinessException(
                        $"Credit limit exceeded for {customer.CustomerName}. " +
                        $"Available credit: {customer.CreditLimit - customer.CurrentOutstanding:N2}.");

                customer.CurrentOutstanding += dto.Amount;
            }

            var payment = new Payment
            {
                InvoiceId = invoice.Id,
                Amount = dto.Amount,
                Method = dto.Method,
                TransactionReference = GenerateTransactionRef(),
                Remarks = dto.Remarks?.Trim(),
                ProcessedBy = dto.ProcessedBy?.Trim() ?? "System",
                PaidAt = DateTime.UtcNow
            };

            await _repo.AddAsync(payment);

            // Determine new invoice status
            decimal newTotalPaid = alreadyPaid + dto.Amount;

            invoice.Status = newTotalPaid >= invoice.TotalAmount
                ? PaymentStatus.Paid
                : PaymentStatus.PartiallyPaid;

            if (invoice.Status == PaymentStatus.Paid)
                invoice.PaidDate = DateTime.UtcNow;

            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Payment {Ref} processed: {Amount} via {Method} for Invoice {Number}",
                payment.TransactionReference, dto.Amount, dto.Method, invoice.InvoiceNumber);

            decimal totalPaidAfter = newTotalPaid;
            return PaymentResponseDto.From(payment, totalPaidAfter);
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<PaymentResponseDto> GetById(int id)
        {
            var payment = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Payment", id);

            var totalPaid = await _repo.GetTotalPaidForInvoiceAsync(payment.InvoiceId);
            return PaymentResponseDto.From(payment, totalPaid);
        }

        public async Task<List<PaymentResponseDto>> GetByInvoice(int invoiceId)
        {
            var invoiceExists = await _context.Invoices.AnyAsync(x => x.Id == invoiceId);
            if (!invoiceExists)
                throw new NotFoundException("Invoice", invoiceId);

            var payments = await _repo.GetByInvoiceIdAsync(invoiceId);
            var totalPaid = await _repo.GetTotalPaidForInvoiceAsync(invoiceId);

            return payments.Select(p => PaymentResponseDto.From(p, totalPaid)).ToList();
        }

        public async Task<List<PaymentResponseDto>> GetAll()
        {
            var payments = await _repo.GetAllAsync();
            var result = new List<PaymentResponseDto>();

            foreach (var p in payments)
            {
                var totalPaid = await _repo.GetTotalPaidForInvoiceAsync(p.InvoiceId);
                result.Add(PaymentResponseDto.From(p, totalPaid));
            }

            return result;
        }

        public async Task<PaymentSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }

        // ── HELPER ────────────────────────────────────────────────

        private static string GenerateTransactionRef() =>
            $"TXN-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }
}
