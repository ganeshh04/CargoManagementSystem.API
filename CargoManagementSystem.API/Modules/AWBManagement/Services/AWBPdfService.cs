using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CargoManagementSystem.API.Modules.AWBManagement.Models;

namespace CargoManagementSystem.API.Modules.AWBManagement.Services
{
    public class AWBPdfService
    {
        public byte[] GeneratePdf(AWB awb)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1.5f, Unit.Centimetre);
                    page.DefaultTextStyle(t => t.FontSize(9).FontFamily("Arial"));

                    page.Header().Column(header =>
                    {
                        header.Item().Row(row =>
                        {
                            // KargIQ Airlines branding
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("MALAYSIA AIRLINES BERHAD")
                                    .Bold().FontSize(14);
                                col.Item().Text("Cargo Management System")
                                    .FontSize(10).FontColor(Colors.Grey.Medium);
                            });
                            row.ConstantItem(160).AlignRight().Column(col =>
                            {
                                col.Item().Text("AIR WAYBILL")
                                    .Bold().FontSize(16);
                                col.Item().Text(awb.AWBNumber)
                                    .Bold().FontSize(13).FontColor("#003087");
                                col.Item().Text($"Issued: {awb.IssueDate:dd MMM yyyy}")
                                    .FontSize(9).FontColor(Colors.Grey.Medium);
                            });
                        });

                        header.Item().PaddingTop(5).BorderBottom(1).BorderColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(10).Column(col =>
                    {
                        // ── Route ──────────────────────────────────
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Border(0.5f).Padding(8).Column(c =>
                            {
                                c.Item().Text("ORIGIN").FontSize(8).FontColor(Colors.Grey.Medium);
                                c.Item().Text(awb.Origin).Bold().FontSize(20);
                            });
                            row.ConstantItem(40).AlignMiddle().AlignCenter()
                                .Text("→").Bold().FontSize(16);
                            row.RelativeItem().Border(0.5f).Padding(8).Column(c =>
                            {
                                c.Item().Text("DESTINATION").FontSize(8).FontColor(Colors.Grey.Medium);
                                c.Item().Text(awb.Destination).Bold().FontSize(20);
                            });
                            row.ConstantItem(10);
                            row.RelativeItem().Border(0.5f).Padding(8).Column(c =>
                            {
                                c.Item().Text("FLIGHT").FontSize(8).FontColor(Colors.Grey.Medium);
                                c.Item().Text(awb.FlightNumber ?? "—").Bold().FontSize(12);
                                c.Item().Text($"Status: {awb.Status}")
                                    .FontSize(8).FontColor(Colors.Grey.Medium);
                            });
                        });

                        col.Item().PaddingTop(10).Row(row =>
                        {
                            // ── Shipper ─────────────────────────────────
                            row.RelativeItem().Border(0.5f).Padding(8).Column(c =>
                            {
                                c.Item().Text("SHIPPER / EXPORTER")
                                    .Bold().FontSize(8).FontColor(Colors.Grey.Darken2);
                                c.Item().PaddingTop(4).Text(awb.ShipperName).Bold();
                                c.Item().Text(awb.ShipperAddress).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(awb.ShipperPhone).FontColor(Colors.Grey.Darken1);
                            });

                            row.ConstantItem(10);

                            // ── Consignee ────────────────────────────────
                            row.RelativeItem().Border(0.5f).Padding(8).Column(c =>
                            {
                                c.Item().Text("CONSIGNEE / IMPORTER")
                                    .Bold().FontSize(8).FontColor(Colors.Grey.Darken2);
                                c.Item().PaddingTop(4).Text(awb.ConsigneeName).Bold();
                                c.Item().Text(awb.ConsigneeAddress).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(awb.ConsigneePhone).FontColor(Colors.Grey.Darken1);
                            });
                        });

                        // ── Cargo Details ─────────────────────────────
                        col.Item().PaddingTop(10).Border(0.5f).Column(c =>
                        {
                            c.Item().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text("CARGO DETAILS").Bold().FontSize(8);

                            c.Item().Padding(8).Row(row =>
                            {
                                row.RelativeItem().Column(cc =>
                                {
                                    cc.Item().Text("Weight").FontSize(8).FontColor(Colors.Grey.Medium);
                                    cc.Item().Text($"{awb.Weight:N2} kg").Bold();
                                });
                                row.RelativeItem().Column(cc =>
                                {
                                    cc.Item().Text("Pieces").FontSize(8).FontColor(Colors.Grey.Medium);
                                    cc.Item().Text($"{awb.Pieces}").Bold();
                                });
                                row.RelativeItem(2).Column(cc =>
                                {
                                    cc.Item().Text("Description").FontSize(8).FontColor(Colors.Grey.Medium);
                                    cc.Item().Text(awb.CargoDescription ?? "General Cargo").Bold();
                                });
                            });
                        });

                        // ── Charges ───────────────────────────────────
                        col.Item().PaddingTop(10).Border(0.5f).Column(c =>
                        {
                            c.Item().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text("CHARGES BREAKDOWN").Bold().FontSize(8);

                            c.Item().Padding(8).Table(t =>
                            {
                                t.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn(3);
                                    cols.RelativeColumn(1);
                                });

                                void Row(string label, decimal amount)
                                {
                                    t.Cell().Text(label).FontColor(Colors.Grey.Darken1);
                                    t.Cell().AlignRight().Text($"{awb.Currency} {amount:N2}");
                                }

                                Row("Weight Charge", awb.WeightCharge);
                                Row("Fuel Surcharge", awb.FuelSurcharge);
                                Row("Security Charge", awb.SecurityCharge);
                                Row("Tax", awb.Tax);

                                // Total row
                                t.Cell().BorderTop(1).PaddingTop(4)
                                    .Text("TOTAL CHARGES").Bold();
                                t.Cell().BorderTop(1).PaddingTop(4).AlignRight()
                                    .Text($"{awb.Currency} {awb.TotalCharges:N2}")
                                    .Bold().FontColor("#003087");
                            });
                        });

                        // ── Signature ─────────────────────────────────
                        col.Item().PaddingTop(20).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().BorderBottom(0.5f).PaddingBottom(2);
                                c.Item().PaddingTop(2).Text("Shipper Signature & Date")
                                    .FontSize(8).FontColor(Colors.Grey.Medium);
                            });
                            row.ConstantItem(20);
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().BorderBottom(0.5f).PaddingBottom(2);
                                c.Item().PaddingTop(2).Text("KargIQ Airlines Authorized Signature")
                                    .FontSize(8).FontColor(Colors.Grey.Medium);
                            });
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("KargIQ Airlines Cargo — AWB ").FontSize(8).FontColor(Colors.Grey.Medium);
                        text.Span(awb.AWBNumber).Bold().FontSize(8).FontColor("#003087");
                        text.Span(" — Generated: ").FontSize(8).FontColor(Colors.Grey.Medium);
                        text.Span(DateTime.UtcNow.ToString("dd MMM yyyy HH:mm UTC"))
                            .FontSize(8).FontColor(Colors.Grey.Medium);
                    });
                });
            }).GeneratePdf();
        }
    }
}
