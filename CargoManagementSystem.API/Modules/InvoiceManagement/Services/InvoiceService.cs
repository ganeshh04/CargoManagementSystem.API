using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.InvoiceManagement.DTOs;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;

using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace CargoManagementSystem.API.Modules.InvoiceManagement.Services
{
    public class InvoiceService
    {
        private readonly AppDbContext
            _context;

        public InvoiceService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Invoice>
        CreateInvoice(
            int bookingId)
        {
            var booking =
            await _context.Bookings

            .Include(
            x => x.Pricing)

            .FirstOrDefaultAsync(
            x => x.Id ==
            bookingId);

            if (booking == null)
            {
                throw new Exception(
                "Booking not found");
            }

            var invoice =
            new Invoice
            {
                BookingId =
                booking.Id,

                InvoiceNumber =
                GenerateInvoiceNo(),

                Amount =
                booking.Pricing
                .TotalAmount,

                DueDate =
                DateTime.UtcNow
                .AddDays(30)
            };

            _context.Invoices
            .Add(invoice);

            await _context
            .SaveChangesAsync();

            return invoice;
        }

        public async Task<List<BillingHistoryDto>>
        BillingHistory(
        int customerId)
        {
            return await _context
            .Invoices

            .Include(
            x => x.Booking)

            .Where(
            x => x.Booking
            .CustomerId
            == customerId)

            .Select(
            x => new
            BillingHistoryDto
            {
                InvoiceNumber =
                x.InvoiceNumber,

                Amount =
                x.Amount,

                PaymentStatus =
                x.Status
                .ToString(),

                InvoiceDate =
                x.InvoiceDate
            })

            .ToListAsync();
        }

        private string
        GenerateInvoiceNo()
        {
            return
            "INV-" +
            DateTime.Now
            .Ticks
            .ToString()
            .Substring(10);
        }

        public byte[] GeneratePdf(Invoice invoice)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);

                    page.Header()
                        .Text("Cargo Invoice")
                        .FontSize(24)
                        .Bold();

                    page.Content()
                        .Column(col =>
                        {
                            col.Item().Text($"Invoice Id: {invoice.Id}");
                            col.Item().Text($"Booking Id: {invoice.BookingId}");
                            col.Item().Text($"Amount: ₹{invoice.Amount}");
                            col.Item().Text($"Status: {invoice.Status}");
                            col.Item().Text($"Date: {invoice.InvoiceDate}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                        });
                });
            }).GeneratePdf();
        }
    }
}