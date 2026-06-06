using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.CustomerManagement.DTOs;
using CargoManagementSystem.API.Modules.CustomerManagement.Models;
using CargoManagementSystem.API.Modules.CustomerManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.CustomerManagement.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _service;

        public CustomerController(CustomerService service)
        {
            _service = service;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/customers
        /// Optional: ?isActive=true&customerType=Corporate
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<CustomerResponseDto>>>> GetAll(
            [FromQuery] bool? isActive,
            [FromQuery] string? customerType)
        {
            var customers = await _service.GetAll(isActive, customerType);
            var dtos = customers.Select(CustomerResponseDto.From).ToList();

            return Ok(ApiResponse<List<CustomerResponseDto>>.Ok(
                dtos, $"{dtos.Count} customers found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/customers/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<CustomerResponseDto>>> GetById(int id)
        {
            var customer = await _service.GetById(id);
            return Ok(ApiResponse<CustomerResponseDto>.Ok(
                CustomerResponseDto.From(customer)));
        }

        // ── GET SUMMARY ───────────────────────────────────────────

        /// <summary>GET /api/customers/summary</summary>
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<CustomerSummaryDto>>> Summary()
        {
            var summary = await _service.GetSummary();
            return Ok(ApiResponse<CustomerSummaryDto>.Ok(summary));
        }

        // ── GET SHIPMENT HISTORY ──────────────────────────────────

        /// <summary>GET /api/customers/{id}/shipment-history</summary>
        [HttpGet("{id:int}/shipment-history")]
        public async Task<ActionResult<ApiResponse<List<CustomerShipmentDto>>>> ShipmentHistory(int id)
        {
            var history = await _service.GetShipmentHistory(id);
            return Ok(ApiResponse<List<CustomerShipmentDto>>.Ok(
                history, $"{history.Count} shipments found."));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/customers</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<CustomerResponseDto>>> Create(
            [FromBody] CreateCustomerDtos dto)
        {
            var customer = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = customer.Id },
                ApiResponse<CustomerResponseDto>.Ok(
                    CustomerResponseDto.From(customer),
                    $"Customer {customer.CustomerCode} created successfully."));
        }

        // ── UPDATE ────────────────────────────────────────────────

        /// <summary>PUT /api/customers/{id}</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<CustomerResponseDto>>> Update(
            int id,
            [FromBody] UpdateCustomerDto dto)
        {
            var customer = await _service.Update(id, dto);
            return Ok(ApiResponse<CustomerResponseDto>.Ok(
                CustomerResponseDto.From(customer),
                "Customer updated successfully."));
        }

        // ── UPDATE CREDIT ─────────────────────────────────────────

        /// <summary>
        /// PATCH /api/customers/{id}/credit
        /// Body: { "amount": 500.00 }
        /// Positive = add to outstanding, Negative = reduce outstanding
        /// </summary>
        [HttpPatch("{id:int}/credit")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> UpdateCredit(
            int id,
            [FromBody] UpdateCreditDto dto)
        {
            var message = await _service.UpdateCredit(id, dto.Amount);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── DEACTIVATE ────────────────────────────────────────────

        /// <summary>DELETE /api/customers/{id}</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> Deactivate(int id)
        {
            var message = await _service.Deactivate(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }

        // ── REACTIVATE ────────────────────────────────────────────

        /// <summary>PATCH /api/customers/{id}/reactivate</summary>
        [HttpPatch("{id:int}/reactivate")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ApiResponse<object>>> Reactivate(int id)
        {
            var message = await _service.Reactivate(id);
            return Ok(ApiResponse<object>.Ok(null, message));
        }
    }

    // Small DTO used only by the credit endpoint
    public class UpdateCreditDto
    {
        public decimal Amount { get; set; }
    }
}
