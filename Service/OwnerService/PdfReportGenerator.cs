using BookingApp.DTO.OwnerDTO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace BookingApp.Service.OwnerService
{
    public static class PdfReportGeneratorQuest
    {
        public static void CreateProfessionalAverageRatingsReport(List<AccommodationAverageRatingReportItemDTO> data, string ownerName)
        {
            if (data == null || data.Count == 0)
            {
                MessageBox.Show("Nema ocena za vaše smeštaje.");
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Title = "Sačuvaj izveštaj",
                FileName = "IzvestajProsecneOcene.pdf",
                Filter = "PDF fajl (*.pdf)|*.pdf"
            };

            if (saveDialog.ShowDialog() != true)
                return;

            string filePath = saveDialog.FileName;

            if (File.Exists(filePath))
            {
                try { File.Delete(filePath); }
                catch (IOException)
                {
                    MessageBox.Show("Fajl je trenutno otvoren. Zatvorite ga i pokušajte ponovo.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "logo.png");

            var report = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Black));

                   
                    page.Header()
                        .PaddingBottom(10)
                        .Row(row =>
                        {
                            if (File.Exists(logoPath))
                                row.ConstantItem(60).Image(logoPath, ImageScaling.FitArea);

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Izveštaj o prosečnim ocenama smeštaja")
                                    .FontSize(20)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken1)
                                    .AlignCenter();

                                col.Item().Text($"Vlasnik smeštaja: {ownerName}")
                                    .FontSize(12)
                                    .FontColor(Colors.Grey.Darken1)
                                    .AlignCenter();

                                col.Item().Text($"Datum: {DateTime.Now:dd.MM.yyyy}  Vreme: {DateTime.Now:HH:mm}")
                                    .FontSize(12)
                                    .FontColor(Colors.Grey.Darken1)
                                    .AlignCenter();
                            });
                        });

                   
                    page.Content()
                        .PaddingVertical(10)
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2); 
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1); 
                                columns.RelativeColumn(1); 
                                columns.RelativeColumn(1); 
                                columns.RelativeColumn(1); 
                            });

                           
                            table.Header(header =>
                            {
                                string[] headers = { "Naziv smeštaja", "Lokacija", "Tip", "Čistoća", "Ponašanje", "Broj ocena" };
                                foreach (var h in headers)
                                    header.Cell()
                                          .Background(Colors.Blue.Lighten4)
                                          .Border(0.7f)
                                          .Padding(5)
                                          .AlignCenter()
                                          .AlignMiddle()
                                          .Text(h)
                                          .SemiBold();
                            });

                           
                            bool isEven = false;
                            float rowHeight = 30f;

                            foreach (var item in data)
                            {
                                var bgColor = isEven ? Colors.Grey.Lighten3 : Colors.White;

                                table.Cell()
                                     .Background(bgColor)
                                     .Border(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .AlignCenter()
                                     .AlignMiddle()
                                     .Text(item.AccommodationName)
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .Border(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .AlignCenter()
                                     .AlignMiddle()
                                     .Text(item.Location)
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .Border(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .AlignCenter()
                                     .AlignMiddle()
                                     .Text(item.Type)
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .Border(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .AlignCenter()
                                     .AlignMiddle()
                                     .Text(item.AvgCleanliness.ToString("F1"))
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .Border(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .AlignCenter()
                                     .AlignMiddle()
                                     .Text(item.AvgOwnerBehavior.ToString("F1"))
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .Border(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .AlignCenter()
                                     .AlignMiddle()
                                     .Text(item.RatingsCount.ToString())
                                     .WrapAnywhere();

                                isEven = !isEven;
                            }
                        });

                    
                    page.Footer()
                        .AlignCenter()
                        .Text(x => x.Span("Napomena: Izveštaj generisan automatski")
                                     .FontColor(Colors.Grey.Darken2)
                                     .FontSize(10));
                });
            });

            report.GeneratePdf(filePath);

            var result = MessageBox.Show("Izveštaj je uspešno sačuvan.\nDa li želite da otvorite PDF sada?",
                                         "Izveštaj",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    string chromePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
                    if (File.Exists(chromePath))
                        Process.Start(new ProcessStartInfo(chromePath, $"\"{filePath}\"") { UseShellExecute = true });
                    else
                        Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Neuspešno otvaranje PDF-a: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
