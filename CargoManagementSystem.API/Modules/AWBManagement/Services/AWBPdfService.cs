using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CargoManagementSystem.API.Modules.AWBManagement.Models;

namespace CargoManagementSystem.API.Modules.AWBManagement.Services
{
    public class AWBPdfService
    {
        public byte[] GeneratePdf(
            AWB awb)
        {
            return Document.Create(
                container =>
                {
                    container.Page(page =>
                    {
                        page.Content()
                        .Column(column =>
                        {
                            column.Item()
                            .Text("AIR WAY BILL");

                            column.Item()
                            .Text(
                            $"AWB: {awb.AWBNumber}");

                            column.Item()
                            .Text(
                            $"Shipper: {awb.ShipperName}");

                            column.Item()
                            .Text(
                            $"Consignee: {awb.ConsigneeName}");
                        });
                    });
                })
                .GeneratePdf();
        }
    }
}