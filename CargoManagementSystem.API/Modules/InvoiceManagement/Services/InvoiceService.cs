using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.InvoiceManagement.DTOs;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;
using CargoManagementSystem.API.Modules.InvoiceManagement.Repository;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CargoManagementSystem.API.Modules.InvoiceManagement.Services
{
    public class InvoiceService
    {
        private readonly IInvoiceRepository _repo;
        private readonly AppDbContext _context;
        private readonly ILogger<InvoiceService> _logger;

        public InvoiceService(IInvoiceRepository repo, AppDbContext context, ILogger<InvoiceService> logger)
        { _repo = repo; _context = context; _logger = logger; }

        public async Task<Invoice> CreateInvoice(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(x => x.Pricing).Include(x => x.Customer).Include(x => x.Flight)
                .FirstOrDefaultAsync(x => x.Id == bookingId)
                ?? throw new NotFoundException("Booking", bookingId);

            if (booking.BookingStatus == Bookings.Models.BookingStatus.Cancelled)
                throw new BusinessException("Cannot create invoice for a cancelled booking.");

            var existing = await _repo.GetByBookingIdAsync(bookingId);
            if (existing != null)
                throw new ConflictException($"Invoice {existing.InvoiceNumber} already exists for Booking {booking.AWBNumber}.");

            decimal weightCharge = booking.Pricing?.WeightCharge ?? booking.Weight * 15;
            decimal fuelSurcharge = booking.Pricing?.FuelSurcharge ?? weightCharge * 0.1667m;
            decimal security = booking.Pricing?.SecurityCharge ?? weightCharge * 0.05m;
            decimal tax = booking.Pricing?.Tax ?? (weightCharge + fuelSurcharge + security) * 0.06m;
            decimal subtotal = weightCharge + fuelSurcharge + security;
            decimal total = subtotal + tax;

            var invoice = new Invoice
            {
                BookingId = bookingId,
                InvoiceNumber = GenerateInvoiceNumber(),
                SubTotal = Math.Round(subtotal, 2),
                WeightCharge = Math.Round(weightCharge, 2),
                FuelSurcharge = Math.Round(fuelSurcharge, 2),
                SecurityCharge = Math.Round(security, 2),
                Tax = Math.Round(tax, 2),
                TotalAmount = Math.Round(total, 2),
                Amount = Math.Round(total, 2),
                Currency = "USD",
                Status = PaymentStatus.Pending,
                IssuedDate = DateTime.UtcNow,
                InvoiceDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(30)
            };

            await _repo.AddAsync(invoice); await _repo.SaveChangesAsync();
            _logger.LogInformation("Invoice {Number} created for Booking {AWB}", invoice.InvoiceNumber, booking.AWBNumber);
            return invoice;
        }

        public async Task<Invoice> MarkPaid(int id)
        {
            var invoice = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Invoice", id);
            if (invoice.Status == PaymentStatus.Paid) throw new ConflictException($"Invoice {invoice.InvoiceNumber} is already paid.");
            if (invoice.Status == PaymentStatus.Cancelled) throw new BusinessException("Cannot mark a cancelled invoice as paid.");
            invoice.Status = PaymentStatus.Paid; invoice.PaidDate = DateTime.UtcNow;
            await _repo.SaveChangesAsync();
            return invoice;
        }

        public async Task<Invoice> UpdateStatus(int id, UpdateInvoiceStatusDto dto)
        {
            var invoice = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Invoice", id);
            if (invoice.Status == PaymentStatus.Paid && dto.Status != PaymentStatus.Refunded)
                throw new BusinessException("Cannot change a paid invoice status (except to Refunded).");
            invoice.Status = dto.Status;
            if (dto.Status == PaymentStatus.Paid) invoice.PaidDate = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(dto.Notes)) invoice.Notes = dto.Notes;
            await _repo.SaveChangesAsync(); return invoice;
        }

        public async Task<Invoice> GetById(int id) =>
            await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Invoice", id);

        public async Task<List<Invoice>> GetAll(PaymentStatus? status = null) => await _repo.GetAllAsync(status);

        public async Task<List<BillingHistoryDto>> BillingHistory(int customerId)
        {
            var exists = await _context.Customers.AnyAsync(x => x.Id == customerId);
            if (!exists) throw new NotFoundException("Customer", customerId);
            return await _repo.GetBillingHistoryAsync(customerId);
        }

        public async Task<InvoiceSummaryDto> GetSummary() => await _repo.GetSummaryAsync();

        public byte[] GeneratePdf(Invoice invoice)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4); page.Margin(1.5f, Unit.Centimetre);
                    page.DefaultTextStyle(t => t.FontSize(9));

                    page.Header().Column(h =>
                    {
                        h.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("MALAYSIA AIRLINES BERHAD").Bold().FontSize(14);
                                c.Item().Text("Cargo Management System").FontSize(10).FontColor(Colors.Grey.Medium);
                            });
                            row.ConstantItem(160).AlignRight().Column(c =>
                            {
                                c.Item().Text("TAX INVOICE").Bold().FontSize(16);
                                c.Item().Text(invoice.InvoiceNumber).Bold().FontSize(12).FontColor("#003087");
                                c.Item().Text($"Date: {invoice.IssuedDate:dd MMM yyyy}").FontColor(Colors.Grey.Medium);
                                c.Item().Text($"Due: {invoice.DueDate:dd MMM yyyy}").FontColor(Colors.Grey.Medium);
                            });
                        });
                        h.Item().PaddingTop(6).BorderBottom(1).BorderColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(12).Column(col =>
                    {
                        col.Item().Border(0.5f).Padding(8).Column(c =>
                        {
                            c.Item().Text("BILL TO").Bold().FontSize(8).FontColor(Colors.Grey.Darken2);
                            c.Item().PaddingTop(4).Text(invoice.Booking?.CustomerName ?? "—").Bold();
                            c.Item().Text($"AWB: {invoice.Booking?.AWBNumber}").FontColor(Colors.Grey.Darken1);
                            c.Item().Text($"Route: {invoice.Booking?.Origin} → {invoice.Booking?.Destination}").FontColor(Colors.Grey.Darken1);
                        });

                        col.Item().PaddingTop(12).Border(0.5f).Column(c =>
                        {
                            c.Item().Background(Colors.Grey.Lighten3).Padding(6).Text("CHARGES").Bold().FontSize(8);
                            c.Item().Table(t =>
                            {
                                t.ColumnsDefinition(cols => { cols.RelativeColumn(4); cols.RelativeColumn(2); cols.RelativeColumn(2); });
                                t.Header(h =>
                                {
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(6).Text("Description").Bold().FontSize(8);
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(6).AlignRight().Text("Details").Bold().FontSize(8);
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"Amount ({invoice.Currency})").Bold().FontSize(8);
                                });
                                void Row(string d, string det, decimal amt)
                                {
                                    t.Cell().BorderBottom(0.5f).Padding(6).Text(d);
                                    t.Cell().BorderBottom(0.5f).Padding(6).AlignRight().Text(det).FontColor(Colors.Grey.Darken1);
                                    t.Cell().BorderBottom(0.5f).Padding(6).AlignRight().Text($"{amt:N2}");
                                }
                                decimal w = invoice.Booking?.Weight ?? 0;
                                Row("Weight Charge", $"{w:N2} kg × $15.00", invoice.WeightCharge);
                                Row("Fuel Surcharge", "16.67%", invoice.FuelSurcharge);
                                Row("Security Charge", "5.00%", invoice.SecurityCharge);
                                Row("Sub Total", string.Empty, invoice.SubTotal);
                                Row("Tax (SST 6%)", "6%", invoice.Tax);
                            });
                            c.Item().Background("#003087").Padding(8).Row(row =>
                            {
                                row.RelativeItem().Text("TOTAL AMOUNT DUE").Bold().FontSize(11).FontColor(Colors.White);
                                row.ConstantItem(140).AlignRight()
                                    .Text($"{invoice.Currency} {invoice.TotalAmount:N2}").Bold().FontSize(12).FontColor(Colors.White);
                            });
                        });

                        col.Item().PaddingTop(10).Row(row =>
                        {
                            row.RelativeItem().Border(0.5f).Padding(8).Column(c =>
                            {
                                c.Item().Text("PAYMENT STATUS").Bold().FontSize(8).FontColor(Colors.Grey.Darken2);
                                c.Item().PaddingTop(4).Text(invoice.Status.ToString()).Bold().FontSize(12).FontColor(
                                    invoice.Status == PaymentStatus.Paid ? Colors.Green.Darken2 : Colors.Orange.Darken2);
                                if (invoice.PaidDate.HasValue)
                                    c.Item().Text($"Paid on: {invoice.PaidDate:dd MMM yyyy}").FontColor(Colors.Grey.Medium);
                            });
                            row.ConstantItem(10);
                            row.RelativeItem().Border(0.5f).Padding(8).Column(c =>
                            {
                                c.Item().Text("PAYMENT DETAILS").Bold().FontSize(8).FontColor(Colors.Grey.Darken2);
                                c.Item().PaddingTop(4).Text("Bank: Maybank Berhad").FontColor(Colors.Grey.Darken1);
                                c.Item().Text("Account: 5140-1234-5678").FontColor(Colors.Grey.Darken1);
                                c.Item().Text("Ref: " + invoice.InvoiceNumber).FontColor(Colors.Grey.Darken1);
                            });
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("KargIQ Airlines Cargo — ").FontSize(8).FontColor(Colors.Grey.Medium);
                        text.Span(invoice.InvoiceNumber).Bold().FontSize(8).FontColor("#003087");
                        text.Span(" — Thank you for your business").FontSize(8).FontColor(Colors.Grey.Medium);
                    });
                });
            }).GeneratePdf();
        }

        private static string GenerateInvoiceNumber() =>
            $"INV-{DateTime.UtcNow.Year}-{new Random().Next(100000, 999999)}";
    }
}
