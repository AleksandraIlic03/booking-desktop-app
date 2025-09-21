using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using iTextSharp.text;
using iTextSharp.text.pdf;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows;
using PdfText = iTextSharp.text;
using SkiaSharp;
using SkiaSharp.Views.WPF;
using PdfWriter = iTextSharp.text.pdf.PdfWriter;

namespace BookingApp.Service.GuestService
{
    public class GuestReportService
    {
        PieChartService chartService = new PieChartService(); 
        public void GeneratePdf(User user, IEnumerable<GuestRating> completedReviews, string filePath)
        {
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                PdfText.Document pdfDoc = new PdfText.Document(PageSize.A4, 25, 25, 30, 30);

                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);

                pdfDoc.Open();

                PdfContentByte cb = writer.DirectContent;
                var font = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

                ColumnText.ShowTextAligned(
                    cb,
                    Element.ALIGN_RIGHT,
                    new Phrase("BookingApp", font),
                    pdfDoc.PageSize.Width - pdfDoc.RightMargin,
                    pdfDoc.PageSize.Height - 20,
                    0
                );

                var titleFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 16, PdfText.Font.BOLD, BaseColor.BLACK);
                var normalFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 12, PdfText.Font.NORMAL, BaseColor.BLACK);
                var dateFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 10, PdfText.Font.ITALIC, BaseColor.GRAY);

                pdfDoc.Add(new PdfText.Paragraph("Average ratings by the owner\r", titleFont));
                pdfDoc.Add(new PdfText.Paragraph($"Guest: {user.Username}", normalFont));
                pdfDoc.Add(new PdfText.Paragraph($"Date: {DateTime.Now:dd.MM.yyyy}", dateFont));
                pdfDoc.Add(new PdfText.Paragraph(" "));

                AddAccommodationAverages(pdfDoc, completedReviews);

                pdfDoc.Add(new PdfText.Paragraph(" "));
                pdfDoc.Add(new PdfText.Paragraph("Detailed Ratings Distribution", titleFont));
                pdfDoc.Add(new PdfText.Paragraph(" "));

                byte[] chartImageBytes = chartService.GenerateRatingsPieCharts(completedReviews);
                if (chartImageBytes != null)
                {
                    PdfText.Image chartImage = PdfText.Image.GetInstance(chartImageBytes);
                    chartImage.ScaleToFit(500f, 350f); 
                    chartImage.Alignment = PdfText.Image.ALIGN_CENTER;
                    pdfDoc.Add(chartImage);
                }

                pdfDoc.Close();
            }

        }
        private void AddAccommodationAverages(PdfText.Document pdfDoc, IEnumerable<GuestRating> reviews)
        {
            var groupedReviews = reviews.GroupBy(r => r.RaterID)
                                        .Select(group => new
                                        {
                                            Owner = group.First().RaterID,
                                            CleanlinessAverage = group.Average(r => r.Cleanliness),
                                            OwnerBehaviorAverage = group.Average(r => r.RuleRespect),
                                            ReviewCount = group.Count()
                                        }).ToList();

            if (!groupedReviews.Any())
            {
                pdfDoc.Add(new PdfText.Paragraph("Nema dostupnih recenzija."));
                return;
            }

            PdfPTable table = new PdfPTable(4) { WidthPercentage = 100 };
            float[] widths = new float[] { 1.5f, 1.0f, 1.0f, 1.5f };
            table.SetWidths(widths);

            var headerFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 12, PdfText.Font.BOLD, BaseColor.BLACK);
            table.AddCell(CreateHeaderCell("Owner", headerFont));
            table.AddCell(CreateHeaderCell("Cleanliness", headerFont));
            table.AddCell(CreateHeaderCell("RuleRespect", headerFont));
            table.AddCell(CreateHeaderCell("NumberOfReviws", headerFont));

            UserRepository repo = new UserRepository();
            foreach (var group in groupedReviews)
            {
                var OwnerName = repo.GetById(group.Owner);
                table.AddCell(CreateDataCell(OwnerName.Username));
                table.AddCell(CreateDataCell($"{group.CleanlinessAverage:F2}"));
                table.AddCell(CreateDataCell($"{group.OwnerBehaviorAverage:F2}"));
                table.AddCell(CreateDataCell(group.ReviewCount.ToString()));
            }

            pdfDoc.Add(table);
        }
        private PdfPCell CreateHeaderCell(string text, PdfText.Font font)
        {
            PdfPCell cell = new PdfPCell(new PdfText.Phrase(text, font))
            {
                BackgroundColor = new BaseColor(240, 240, 240),
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 5
            };
            return cell;
        }

        private PdfPCell CreateDataCell(string text)
        {
            PdfPCell cell = new PdfPCell(new PdfText.Phrase(text))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 5
            };
            return cell;
        }
    }
}
