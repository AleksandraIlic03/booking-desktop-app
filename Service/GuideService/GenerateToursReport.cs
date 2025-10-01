using BookingApp.DTO.GuideDTO;
using BookingApp.Model.GuideModel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;

namespace BookingApp.Service.GuideService
{
    public static class TourReportGenerator
    {
        public static void GenerateToursReport(List<Tour> tours, DateTime startDate, DateTime endDate)
        {
            var toursInPeriod = tours
                .SelectMany(t => t.StartTimes
                    .Where(st => st >= startDate && st <= endDate)
                    .Select(st => new { Tour = t, StartTime = st }))
                .OrderBy(x => x.StartTime)
                .ToList();

            if (toursInPeriod.Count == 0)
            {
                MessageBox.Show("Nema tura u ovom periodu.");
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Title = "Sačuvaj izveštaj",
                FileName = "IzvestajTura.pdf",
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

            var report = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Black));

                    // Header
                    page.Header()
                        .Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Izveštaj o zakazanim turama")
                                    .FontSize(18)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken1)
                                    .AlignCenter();

                                col.Item().Text($"Period: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}")
                                    .FontSize(12)
                                    .FontColor(Colors.Grey.Darken1)
                                    .AlignCenter();

                                col.Item().Text($"Datum generisanja: {DateTime.Now:dd.MM.yyyy HH:mm}")
                                    .FontSize(12)
                                    .FontColor(Colors.Grey.Darken1)
                                    .AlignCenter();
                            });
                        });

                    // Content Table
                    page.Content()
                        .PaddingVertical(10)
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Naziv ture
                                columns.RelativeColumn(2); // Datum početka
                                columns.RelativeColumn(2); // Lokacija
                            });

                            table.Header(header =>
                            {
                                string[] headers = { "Naziv ture", "Datum početka", "Lokacija" };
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
                            float rowHeight = 25f;

                            foreach (var item in toursInPeriod)
                            {
                                var bgColor = isEven ? Colors.Grey.Lighten3 : Colors.White;

                                table.Cell().Background(bgColor).Border(0.7f).MinHeight(rowHeight)
                                     .Padding(5).AlignCenter().AlignMiddle()
                                     .Text(item.Tour.Name);

                                table.Cell().Background(bgColor).Border(0.7f).MinHeight(rowHeight)
                                     .Padding(5).AlignCenter().AlignMiddle()
                                     .Text(item.StartTime.ToString("dd.MM.yyyy HH:mm"));

                                table.Cell().Background(bgColor).Border(0.7f).MinHeight(rowHeight)
                                     .Padding(5).AlignCenter().AlignMiddle()
                                     .Text(item.Tour.Location.ToString());

                                isEven = !isEven;
                            }
                        });

                    // Footer
                    page.Footer()
                        .AlignCenter()
                        .Text(x => x.Span("Izveštaj generisan automatski").FontSize(10).FontColor(Colors.Grey.Darken2));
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
