using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.InvoiceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.InvoiceManagement.Controllers
{
    [ApiController]
    [Route("api/invoices")]
    [Authorize]
    public class InvoiceController
        : ControllerBase
    {
        private readonly InvoiceService _service;
        private readonly AppDbContext _context;


        public InvoiceController(
            InvoiceService service, AppDbContext context)
        {
            _service = service;
            _context= context;
        }

        [HttpPost(
        "{bookingId}")]

        public async Task<IActionResult>
        Create(
        int bookingId)
        {
            return Ok(
            await _service
            .CreateInvoice(
            bookingId));
        }

        [HttpGet(
        "history/{customerId}")]

        public async Task<IActionResult>
        History(
        int customerId)
        {
            return Ok(
            await _service
            .BillingHistory(
            customerId));
        }

        [HttpGet("pdf/{id}")]
        public async Task<IActionResult>
DownloadPdf(int id)
        {
            var invoice =
                await _context.Invoices
                .FirstOrDefaultAsync(
                x => x.Id == id);

            if (invoice == null)
                return NotFound();

            var pdf =
                _service.GeneratePdf(invoice);

            return File(
                pdf,
                "application/pdf",
                $"{invoice.InvoiceNumber}.pdf");
        }
    }
}