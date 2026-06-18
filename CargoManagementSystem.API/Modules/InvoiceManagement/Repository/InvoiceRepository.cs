using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.InvoiceManagement.DTOs;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.InvoiceManagement.Repository
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly AppDbContext _context;
        public InvoiceRepository(AppDbContext context) { _context = context; }

        public async Task<Invoice?> GetByIdAsync(int id) =>
            await _context.Invoices.Include(x => x.Booking).ThenInclude(b => b.Customer)
                .FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Invoice?> GetByBookingIdAsync(int bookingId) =>
            await _context.Invoices.Include(x => x.Booking)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);

        public async Task<Invoice?> GetByNumberAsync(string invoiceNumber) =>
            await _context.Invoices.Include(x => x.Booking)
                .FirstOrDefaultAsync(x => x.InvoiceNumber == invoiceNumber);

        public async Task<List<Invoice>> GetAllAsync(PaymentStatus? status = null)
        {
            var query = _context.Invoices.Include(x => x.Booking).AsQueryable();
            if (status.HasValue) query = query.Where(x => x.Status == status.Value);
            return await query.OrderByDescending(x => x.IssuedDate).ToListAsync();
        }

        public async Task<List<BillingHistoryDto>> GetBillingHistoryAsync(int customerId)
        {
            return await _context.Invoices
                .Include(x => x.Booking)
                .Where(x => x.Booking.CustomerId == customerId)
                .OrderByDescending(x => x.IssuedDate)
                .Select(x => new BillingHistoryDto
                {
                    InvoiceNumber = x.InvoiceNumber,
                    AWBNumber     = x.Booking.AWBNumber,
                    Origin        = x.Booking.Origin,
                    Destination   = x.Booking.Destination,
                    Amount        = x.TotalAmount,
                    PaymentStatus = x.Status.ToString(),
                    InvoiceDate   = x.InvoiceDate,
                    DueDate       = x.DueDate,
                    PaidDate      = x.PaidDate
                }).ToListAsync();
        }

        public async Task<InvoiceSummaryDto> GetSummaryAsync()
        {
            var invoices = await _context.Invoices.ToListAsync();
            var now = DateTime.UtcNow;
            return new InvoiceSummaryDto
            {
                Total          = invoices.Count,
                Pending        = invoices.Count(x => x.Status == PaymentStatus.Pending && x.DueDate >= now),
                Paid           = invoices.Count(x => x.Status == PaymentStatus.Paid),
                Overdue        = invoices.Count(x => x.Status == PaymentStatus.Pending && x.DueDate < now),
                Cancelled      = invoices.Count(x => x.Status == PaymentStatus.Cancelled),
                TotalRevenue   = invoices.Sum(x => x.TotalAmount),
                PaidRevenue    = invoices.Where(x => x.Status == PaymentStatus.Paid).Sum(x => x.TotalAmount),
                PendingRevenue = invoices.Where(x => x.Status == PaymentStatus.Pending).Sum(x => x.TotalAmount)
            };
        }

        public async Task AddAsync(Invoice invoice) => await _context.Invoices.AddAsync(invoice);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
