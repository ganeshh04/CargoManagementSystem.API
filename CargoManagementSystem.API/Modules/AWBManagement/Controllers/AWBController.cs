using CargoManagementSystem.API.Common.Responses;
using CargoManagementSystem.API.Modules.AWBManagement.DTOs;
using CargoManagementSystem.API.Modules.AWBManagement.Models;
using CargoManagementSystem.API.Modules.AWBManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.AWBManagement.Controllers
{
    [ApiController]
    [Route("api/awb")]
    [Authorize]
    public class AWBController : ControllerBase
    {
        private readonly AWBService _service;
        private readonly AWBPdfService _pdfService;

        public AWBController(
            AWBService service,
            AWBPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        // ── GET ALL ───────────────────────────────────────────────

        /// <summary>
        /// GET /api/awb
        /// Optional: ?status=Issued
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<List<AWBResponseDto>>>> GetAll(
            [FromQuery] AWBStatus? status)
        {
            var awbs = await _service.GetAll(status);
            var dtos = awbs.Select(AWBResponseDto.From).ToList();

            return Ok(ApiResponse<List<AWBResponseDto>>.Ok(
                dtos, $"{dtos.Count} AWBs found."));
        }

        // ── GET BY ID ─────────────────────────────────────────────

        /// <summary>GET /api/awb/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<AWBResponseDto>>> GetById(int id)
        {
            var awb = await _service.GetById(id);
            return Ok(ApiResponse<AWBResponseDto>.Ok(AWBResponseDto.From(awb)));
        }

        // ── GET BY AWB NUMBER ─────────────────────────────────────

        /// <summary>GET /api/awb/number/{awbNumber}</summary>
        [HttpGet("number/{awbNumber}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AWBResponseDto>>> GetByNumber(
            string awbNumber)
        {
            var awb = await _service.GetByNumber(awbNumber);
            return Ok(ApiResponse<AWBResponseDto>.Ok(AWBResponseDto.From(awb)));
        }

        // ── CREATE ────────────────────────────────────────────────

        /// <summary>POST /api/awb — issue a new AWB</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<AWBResponseDto>>> Create(
            [FromBody] CreateAWBDto dto)
        {
            var awb = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = awb.Id },
                ApiResponse<AWBResponseDto>.Ok(
                    AWBResponseDto.From(awb),
                    $"AWB {awb.AWBNumber} issued successfully."));
        }

        // ── UPDATE STATUS ─────────────────────────────────────────

        /// <summary>
        /// PUT /api/awb/status
        /// Body: { "awbId": 1, "status": "InTransit" }
        /// </summary>
        [HttpPut("status")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<ActionResult<ApiResponse<AWBResponseDto>>> UpdateStatus(
            [FromBody] UpdateAWBStatusDto dto)
        {
            var awb = await _service.UpdateStatus(dto);
            return Ok(ApiResponse<AWBResponseDto>.Ok(
                AWBResponseDto.From(awb),
                $"AWB {awb.AWBNumber} status updated to {awb.Status}."));
        }

        // ── DOWNLOAD PDF ──────────────────────────────────────────

        /// <summary>GET /api/awb/{id}/pdf — download professional PDF</summary>
        [HttpGet("{id:int}/pdf")]
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var awb = await _service.GetById(id);
            var pdf = _pdfService.GeneratePdf(awb);

            return File(
                pdf,
                "application/pdf",
                $"AWB-{awb.AWBNumber}-{DateTime.UtcNow:yyyyMMdd}.pdf");
        }
    }
}
