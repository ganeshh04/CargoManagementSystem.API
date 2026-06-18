using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.PaymentManagement.DTOs;
using CargoManagementSystem.API.Modules.PaymentManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.PaymentManagement.Controllers
{
    [ApiController]
    [Route("api/payments")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly PaymentService _service;

        public PaymentController(PaymentService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>GET /api/payments</summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<List<PaymentResponseDto>>>> GetAll()
        {
            var payments = await _service.GetAll();
            return Ok(ApiResponse<List<PaymentResponseDto>>.Ok(
                payments, $"{payments.Count} payments found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/payments/{id}</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<PaymentResponseDto>>> GetById(int id)
        {
            var payment = await _service.GetById(id);
            return Ok(ApiResponse<PaymentResponseDto>.Ok(payment));
        }

        // ── GET BY INVOICE ────────────────────────────────────────

        /// <summary>GET /api/payments/invoice/{invoiceId}</summary>
        [HttpGet("invoice/{invoiceId:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<List<PaymentResponseDto>>>> GetByInvoice(
            int invoiceId)
        {
            var payments = await _service.GetByInvoice(invoiceId);
            return Ok(ApiResponse<List<PaymentResponseDto>>.Ok(
                payments, $"{payments.Count} payments found for this invoice."));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/payments/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<PaymentSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<PaymentSummaryDto>.Ok(summary));
        }

        // ── PROCESS PAYMENT ───────────────────────────────────────

        /// <summary>
        /// POST /api/payments
        /// Body: { "invoiceId": 1, "amount": 5000, "method": "BankTransfer", "remarks": "..." }
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<PaymentResponseDto>>> Pay(
            [FromBody] PaymentDto dto)
        {
            var payment = await _service.ProcessPayment(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = payment.Id },
                ApiResponse<PaymentResponseDto>.Ok(
                    payment,
                    $"Payment of {payment.Amount:N2} recorded via {payment.Method}. " +
                    $"Invoice status: {payment.InvoiceStatus}."));
        }
    }
}
