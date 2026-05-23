using CargoManagementSystem.API.Modules.DangerousGoods.DTOs;
using CargoManagementSystem.API.Modules.DangerousGoods.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.DangerousGoods.Controllers
{
    [ApiController]
    [Route(
    "api/dangerous-goods")]

    [Authorize]

    public class
    DangerousGoodsController
    : ControllerBase
    {
        private readonly
        DangerousGoodsService
        _service;

        public DangerousGoodsController(
            DangerousGoodsService service)
        {
            _service = service;
        }

        [HttpPost]

        [Authorize(
        Roles =
        "Admin,WarehouseStaff")]

        public async
        Task<IActionResult>
        Create(
        DangerousGoodsDto request)
        {
            return Ok(
            await _service
            .Create(request));
        }
    }
}