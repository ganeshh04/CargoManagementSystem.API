using CargoManagementSystem.API.Modules.AWBManagement.DTOs;
using CargoManagementSystem.API.Modules.AWBManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagementSystem.API.Modules.AWBManagement.Controllers
{
    [ApiController]
    [Route("api/awb")]
    [Authorize]
    public class AWBController
        : ControllerBase
    {
        private readonly AWBService
            _service;

        private readonly
        AWBPdfService
            _pdfService;

        public AWBController(
            AWBService service,
            AWBPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        [HttpPost]
        public async Task<IActionResult>
        Create(CreateAWBDto request)
        {
            return Ok(
                await _service
                .Create(request));
        }

        [HttpGet("{id}/pdf")]
        public async Task<IActionResult>
        DownloadPdf(int id)
        {
            var awb =
                await _service
                .GetById(id);

            var pdf =
                _pdfService
                .GeneratePdf(awb);

            return File(
                pdf,
                "application/pdf",
                $"AWB-{awb.AWBNumber}.pdf");
        }

        [HttpPut("status")]

                public async Task<IActionResult>UpdateStatus(UpdateAWBStatusDto request)
                {
                    return Ok(
                    await _service
                    .UpdateStatus(
                        request));
                }
    }
}   