using BookingApp.DTO.OwnerDTO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
namespace BookingApp.Service.OwnerService
{
    public static class PdfReportGeneratorQuest
    {
        public static void CreateProfessionalAverageRatingsReport(List<AccommodationAverageRatingReportItemDTO> data, string ownerName)
        {
            if (!HasData(data)) return;
            string filePath = PdfReportFileService.ShowSaveDialog();
            if (string.IsNullOrEmpty(filePath)) return;
            if (!PdfReportFileService.EnsureFileIsWritable(filePath)) return;
            string logoPath = PdfReportFileService.GetLogoPath();
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    ConfigurePage(page);
                    BuildHeader(page, ownerName, logoPath);
                    BuildContent(page, data);
                    BuildFooter(page);
                });
            });
            document.GeneratePdf(filePath);
            PdfReportFileService.AskToOpenPdf(filePath);
        }
        private static bool HasData(List<AccommodationAverageRatingReportItemDTO> data)
        {
            if (data == null || data.Count == 0)
            {
                MessageBox.Show("Nema ocena za vaše smeštaje.");
                return false;
            }
            return true;
        }
        private static void ConfigurePage(PageDescriptor page)
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Black));
        }
        private static void BuildHeader(PageDescriptor page, string ownerName, string logoPath)
        {
            page.Header()
                .PaddingBottom(10)
                .Row(row =>
                {
                    if (File.Exists(logoPath))
                        row.ConstantItem(60).Image(logoPath, ImageScaling.FitArea);

                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("Izveštaj o prosečnim ocenama smeštaja").FontSize(20).Bold().FontColor(Colors.Blue.Darken1).AlignCenter();
                        col.Item().Text($"Vlasnik smeštaja: {ownerName}").FontSize(12).FontColor(Colors.Grey.Darken1).AlignCenter();
                        col.Item().Text($"Datum: {DateTime.Now:dd.MM.yyyy}  Vreme: {DateTime.Now:HH:mm}").FontSize(12).FontColor(Colors.Grey.Darken1).AlignCenter();
                    });
                });
        }
        private static void BuildContent(PageDescriptor page, List<AccommodationAverageRatingReportItemDTO> data)
        {
            page.Content().PaddingVertical(10).Table(table =>
            {
                PdfReportTableService.BuildTable(table, data);
            });
        }
        private static void BuildFooter(PageDescriptor page)
        {
            page.Footer().AlignCenter().Text(x => x.Span("Napomena: Izveštaj generisan automatski").FontColor(Colors.Grey.Darken2).FontSize(10));
        }
    }
}
