using System.Text.Json;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Handlers;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Controllers
{
    [ApiController]
    [Route("api/cargo-registration")]
    [Authorize]
    public class CargoRegistrationController : ControllerBase
    {
        private readonly CargoHandlerFactory _factory;

        public CargoRegistrationController(CargoHandlerFactory factory)
        {
            _factory = factory;
        }

        /// <summary>
        /// POST /api/cargo-registration/{bookingId}?type=DangerousGoods
        /// Body: the type-specific payload (DangerousGoodsDto or SpecialCargoDto shape)
        /// </summary>
        [HttpPost("{bookingId:int}")]
        public async Task<IActionResult> Register(
            int bookingId,
            [FromQuery] CargoRegistrationType type,
            [FromBody] JsonElement payload)
        {
            var handler = _factory.GetHandler(type);
            var result = await handler.RegisterAsync(bookingId, payload);
            return Ok(result);
        }
    }
}