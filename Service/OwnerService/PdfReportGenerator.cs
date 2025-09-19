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

            // Save dialog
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

            // Putanja do loga u Resources/Images
            string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "logo.png");

            // Kreiranje PDF dokumenta
            var report = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Black));

                    // --- HEADER ---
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

                              col.Item().Text($"Generisao: {ownerName}")
                                  .FontSize(12)
                                  .FontColor(Colors.Grey.Darken1)
                                  .AlignCenter();

                              col.Item().Text($"Datum: {DateTime.Now:dd.MM.yyyy}  Vreme: {DateTime.Now:HH:mm}")
                                .FontSize(12)
                                .FontColor(Colors.Grey.Darken1)
                                .AlignCenter();
                          });
                      }); 
                    // --- TABELA ---
                    page.Content()
                        .PaddingVertical(10)
                        .Table(table =>
                        {
                            // Relative columns za fleksibilno prelamanje
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2); // Naziv
                                columns.RelativeColumn(2); // Lokacija
                                columns.RelativeColumn(1); // Tip
                                columns.RelativeColumn(1); // Čistoća
                                columns.RelativeColumn(1); // Ponašanje
                                columns.RelativeColumn(1); // Broj ocena
                            });

                            // Zaglavlje tabele
                            table.Header(header =>
                            {
                                string[] headers = { "Naziv smeštaja", "Lokacija", "Tip", "Čistoća", "Ponašanje", "Broj ocena" };
                                foreach (var h in headers)
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(3).Text(h).SemiBold();
                            });

                            // Redovi podataka sa naizmeničnim bojama
                            // Redovi podataka sa linijom između svakog reda
                            bool isEven = false;
                            float rowHeight = 20f; // visina reda

                            foreach (var item in data)
                            {
                                var bgColor = isEven ? Colors.Grey.Lighten3 : Colors.White;

                                table.Cell()
                                     .Background(bgColor)
                                     .BorderBottom(0.7f) // linija ispod reda
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .Text(item.AccommodationName)
                                     .AlignCenter()
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .BorderBottom(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .Text(item.Location)
                                     .AlignCenter()
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .BorderBottom(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .Text(item.Type)
                                     .AlignCenter()
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .BorderBottom(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .Text(item.AvgCleanliness.ToString("F1"))
                                     .AlignCenter()
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .BorderBottom(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .Text(item.AvgOwnerBehavior.ToString("F1"))
                                     .AlignCenter()
                                     .WrapAnywhere();

                                table.Cell()
                                     .Background(bgColor)
                                     .BorderBottom(0.7f)
                                     .MinHeight(rowHeight)
                                     .Padding(5)
                                     .Text(item.RatingsCount.ToString())
                                     .AlignCenter()
                                     .WrapAnywhere();

                                isEven = !isEven;
                            }

                        });

                    // --- FOOTER ---
                    page.Footer()
                        .AlignCenter()
                        .Text(x => x.Span("Napomena: Izveštaj generisan automatski").FontColor(Colors.Grey.Darken2).FontSize(10));
                });
            });

            // Generisanje PDF-a
            report.GeneratePdf(filePath);

            // Otvaranje PDF-a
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
