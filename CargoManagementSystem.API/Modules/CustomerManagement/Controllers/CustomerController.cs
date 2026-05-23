using CargoManagementSystem.API.Modules.CustomerManagement.DTOs;
using CargoManagementSystem.API.Modules.CustomerManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.CustomerManagement.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize]
    public class CustomerController
        : ControllerBase
    {
        private readonly
        CustomerService
        _service;

        public CustomerController(
            CustomerService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles =
        "Admin,Agent")]
        public async Task<IActionResult>
        Create(
        CreateCustomerDto request)
        {
            return Ok(
                await _service
                .Create(request));
        }

        [HttpGet(
        "{customerId}/history")]

        public async Task<IActionResult>
        ShipmentHistory(
        int customerId)
        {
            return Ok(
            await _service
            .GetShipmentHistory(
            customerId));
        }
    }
}