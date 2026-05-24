using CargoManagementSystem.API.Modules.PaymentManagement.DTOs;
using CargoManagementSystem.API.Modules.PaymentManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.PaymentManagement.Controllers
{
    [ApiController]
    [Route("api/payments")]
    [Authorize]
    public class PaymentController
        : ControllerBase
    {
        private readonly
        PaymentService
        _service;

        public PaymentController(
            PaymentService service)
        {
            _service = service;
        }

        [HttpPost]

        public async Task<IActionResult>
        Pay(
        PaymentDto request)
        {
            return Ok(
            await _service
            .ProcessPayment(
            request));
        }
    }
}