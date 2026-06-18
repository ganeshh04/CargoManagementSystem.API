using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.InvoiceManagement.DTOs;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;
using CargoManagementSystem.API.Modules.InvoiceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.InvoiceManagement.Controllers
{
    [ApiController]
    [Route("api/invoices")]
    [Authorize]
    public class InvoiceController : ControllerBase
    {
        private readonly InvoiceService _service;

        public InvoiceController(InvoiceService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>GET /api/invoices?status=Pending</summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<List<InvoiceResponseDto>>>> GetAll(
            [FromQuery] PaymentStatus? status)
        {
            var invoices = await _service.GetAll(status);
            var dtos = invoices.Select(InvoiceResponseDto.From).ToList();
            return Ok(ApiResponse<List<InvoiceResponseDto>>.Ok(
                dtos, $"{dtos.Count} invoices found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/invoices/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<InvoiceResponseDto>>> GetById(int id)
        {
            var invoice = await _service.GetById(id);
            return Ok(ApiResponse<InvoiceResponseDto>.Ok(InvoiceResponseDto.From(invoice)));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/invoices/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<InvoiceSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<InvoiceSummaryDto>.Ok(summary));
        }

        // ── BILLING HISTORY ───────────────────────────────────────

        /// <summary>GET /api/invoices/history/{customerId}</summary>
        [HttpGet("history/{customerId:int}")]
        public async Task<ActionResult<ApiResponse<List<BillingHistoryDto>>>> History(
            int customerId)
        {
            var history = await _service.BillingHistory(customerId);
            return Ok(ApiResponse<List<BillingHistoryDto>>.Ok(
                history, $"{history.Count} invoices found."));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/invoices/{bookingId}</summary>
        [HttpPost("{bookingId:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<InvoiceResponseDto>>> Create(int bookingId)
        {
            var invoice = await _service.CreateInvoice(bookingId);
            return CreatedAtAction(
                nameof(GetById),
                new { id = invoice.Id },
                ApiResponse<InvoiceResponseDto>.Ok(
                    InvoiceResponseDto.From(invoice),
                    $"Invoice {invoice.InvoiceNumber} created — {invoice.Currency} {invoice.TotalAmount:N2} due {invoice.DueDate:dd MMM yyyy}."));
        }

        // ── MARK PAID ─────────────────────────────────────────────

        /// <summary>PUT /api/invoices/{id}/mark-paid</summary>
        [HttpPut("{id:int}/mark-paid")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<InvoiceResponseDto>>> MarkPaid(int id)
        {
            var invoice = await _service.MarkPaid(id);
            return Ok(ApiResponse<InvoiceResponseDto>.Ok(
                InvoiceResponseDto.From(invoice),
                $"Invoice {invoice.InvoiceNumber} marked as paid."));
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        /// <summary>PATCH /api/invoices/{id}/status</summary>
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<InvoiceResponseDto>>> UpdateStatus(
            int id, [FromBody] UpdateInvoiceStatusDto dto)
        {
            var invoice = await _service.UpdateStatus(id, dto);
            return Ok(ApiResponse<InvoiceResponseDto>.Ok(
                InvoiceResponseDto.From(invoice),
                $"Invoice status updated to {invoice.Status}."));
        }

        // ── DOWNLOAD PDF ──────────────────────────────────────────

        /// <summary>GET /api/invoices/{id}/pdf</summary>
        [HttpGet("{id:int}/pdf")]
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var invoice = await _service.GetById(id);
            var pdf = _service.GeneratePdf(invoice);
            return File(
                pdf,
                "application/pdf",
                $"{invoice.InvoiceNumber}-{DateTime.UtcNow:yyyyMMdd}.pdf");
        }
    }
}
