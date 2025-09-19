using BookingApp.Model.OwnerModel;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Diagnostics;
using static System.Windows.Forms.AxHost;
using BookingApp.DTO.OwnerDTO;

namespace BookingApp.Service.OwnerService
{
    public class PdfReportGenerator
    {
        public static void CreateAverageRatingsReport(List<AccommodationAverageRatingReportItemDTO> data)
        {
           
            string projectFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
            string reportsFolder = Path.Combine(projectFolder, "Reports");
            if (!Directory.Exists(reportsFolder))
                Directory.CreateDirectory(reportsFolder);

            string filePath = Path.Combine(reportsFolder, "IzvestajProsecneOcene.pdf");

         
            if (File.Exists(filePath))
            {
                try { File.Delete(filePath); }
                catch (IOException ex)
                {
                    throw new IOException("Fajl je trenutno otvoren. Zatvorite ga i pokušajte ponovo.", ex);
                }
            }

     
            using (var document = new PdfDocument())
            {
                var page = document.AddPage();
                var gfx = XGraphics.FromPdfPage(page);
                var fontTitle = new XFont("Verdana", 16, XFontStyle.Bold);
                var fontHeader = new XFont("Verdana", 12, XFontStyle.Bold);
                var font = new XFont("Verdana", 12);

                double y = 30;
                gfx.DrawString("Izveštaj o prosečnim ocenama smeštaja", fontTitle, XBrushes.Black, new XPoint(30, y));
                y += 40;

               
                double[] columnWidths = { 120, 150, 80, 60, 80, 60 };
                string[] headers = { "Naziv smeštaja", "Lokacija", "Tip", "Čistoća", "Ponašanje", "Broj ocena" };

                double x = 30;
                for (int i = 0; i < headers.Length; i++)
                {
                    gfx.DrawString(headers[i], fontHeader, XBrushes.Black,
                        new XRect(x, y, columnWidths[i], 25), XStringFormats.TopLeft);
                    x += columnWidths[i];
                }
                gfx.DrawLine(XPens.Black, 30, y + 20, 30 + columnWidths.Sum(), y + 20);

                y += 25;
                foreach (var item in data)
                {
                    x = 30;
                    gfx.DrawString(item.AccommodationName, font, XBrushes.Black, new XRect(x, y, columnWidths[0], 25), XStringFormats.TopLeft);
                    x += columnWidths[0];
                    gfx.DrawString(item.Location, font, XBrushes.Black, new XRect(x, y, columnWidths[1], 25), XStringFormats.TopLeft);
                    x += columnWidths[1];
                    gfx.DrawString(item.Type, font, XBrushes.Black, new XRect(x, y, columnWidths[2], 25), XStringFormats.TopLeft);
                    x += columnWidths[2];
                    gfx.DrawString(item.AvgCleanliness.ToString("F1"), font, XBrushes.Black, new XRect(x, y, columnWidths[3], 25), XStringFormats.TopLeft);
                    x += columnWidths[3];
                    gfx.DrawString(item.AvgOwnerBehavior.ToString("F1"), font, XBrushes.Black, new XRect(x, y, columnWidths[4], 25), XStringFormats.TopLeft);
                    x += columnWidths[4];
                    gfx.DrawString(item.RatingsCount.ToString(), font, XBrushes.Black, new XRect(x, y, columnWidths[5], 25), XStringFormats.TopLeft);

                    gfx.DrawLine(XPens.Black, 30, y + 25, 30 + columnWidths.Sum(), y + 25);

                    y += 25;

                  
                    if (y + 25 > page.Height)
                    {
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        y = 30;
                    }
                }

                document.Save(filePath);
            }

            string chromePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
            if (File.Exists(chromePath))
                Process.Start(new ProcessStartInfo(chromePath, $"\"{filePath}\"") { UseShellExecute = true });
            else
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }
    }
}
