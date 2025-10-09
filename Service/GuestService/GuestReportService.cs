using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PdfText = iTextSharp.text;
using PdfWriter = iTextSharp.text.pdf.PdfWriter;

namespace BookingApp.Service.GuestService
{
    public class GuestReportService
    {
        private readonly PieChartService _chartService = new PieChartService();
        private readonly UserRepository _userRepository = new UserRepository();
        public void GeneratePdf(User user, IEnumerable<GuestRating> completedReviews, string filePath)
        {
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            using (PdfText.Document pdfDoc = new PdfText.Document(PageSize.A4, 25, 25, 30, 30))
            {
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                AddHeader(pdfDoc, writer);
                AddTitleSection(pdfDoc, user);
                AddAccommodationAverages(pdfDoc, completedReviews);
                AddRatingsChart(pdfDoc, completedReviews);

                pdfDoc.Close();
            }
        }
        private void AddHeader(PdfText.Document pdfDoc, PdfWriter writer)
        {
            PdfContentByte cb = writer.DirectContent;
            var headerFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 14, PdfText.Font.NORMAL, BaseColor.BLACK);

            ColumnText.ShowTextAligned(cb, Element.ALIGN_RIGHT, new Phrase("BookingApp", headerFont),
                pdfDoc.PageSize.Width - pdfDoc.RightMargin, pdfDoc.PageSize.Height - 20, 0);
        }
        private void AddTitleSection(PdfText.Document pdfDoc, User user)
        {
            var titleFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 16, PdfText.Font.BOLD, BaseColor.BLACK);
            var normalFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 12, PdfText.Font.NORMAL, BaseColor.BLACK);
            var dateFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 10, PdfText.Font.ITALIC, BaseColor.GRAY);

            pdfDoc.Add(new PdfText.Paragraph("Average ratings by the owner\r", titleFont));
            pdfDoc.Add(new PdfText.Paragraph($"Guest: {user.Username}", normalFont));
            pdfDoc.Add(new PdfText.Paragraph($"Date: {DateTime.Now:dd.MM.yyyy}", dateFont));
            pdfDoc.Add(new PdfText.Paragraph(" "));
        }
        private void AddAccommodationAverages(PdfText.Document pdfDoc, IEnumerable<GuestRating> reviews)
        {
            var groupedReviews = CalculateAverages(reviews);

            if (!groupedReviews.Any())
            {
                pdfDoc.Add(new PdfText.Paragraph("Nema dostupnih recenzija."));
                return;
            }

            PdfPTable table = CreateAveragesTable(groupedReviews);
            pdfDoc.Add(table);
        }
        private List<OwnerStatusDTO> CalculateAverages(IEnumerable<GuestRating> reviews)
        {
            return reviews.GroupBy(r => r.RaterID)
                         .Select(group => new OwnerStatusDTO
                         {
                             OwnerId = group.First().RaterID,
                             CleanlinessAvg = (double)group.Average(r => r.Cleanliness),
                             RuleRespectAvg = (double)group.Average(r => r.RuleRespect),
                             Count = group.Count()
                         }).ToList();
        }
        private PdfPTable CreateAveragesTable(List<OwnerStatusDTO> stats)
        {
            PdfPTable table = new PdfPTable(4) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 1.5f, 1.0f, 1.0f, 1.5f });

            AddTableHeaders(table);
            AddTableRows(table, stats);

            return table;
        }
        private void AddTableHeaders(PdfPTable table)
        {
            var headerFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 12, PdfText.Font.BOLD, BaseColor.BLACK);

            table.AddCell(CreateHeaderCell("Owner", headerFont));
            table.AddCell(CreateHeaderCell("Cleanliness", headerFont));
            table.AddCell(CreateHeaderCell("RuleRespect", headerFont));
            table.AddCell(CreateHeaderCell("NumberOfReviews", headerFont));
        }
        private void AddTableRows(PdfPTable table, List<OwnerStatusDTO> stats)
        {
            foreach (var stat in stats)
            {
                var owner = _userRepository.GetById(stat.OwnerId);
                table.AddCell(CreateDataCell(owner.Username));
                table.AddCell(CreateDataCell($"{stat.CleanlinessAvg:F2}"));
                table.AddCell(CreateDataCell($"{stat.RuleRespectAvg:F2}"));
                table.AddCell(CreateDataCell(stat.Count.ToString()));
            }
        }
        private void AddRatingsChart(PdfText.Document pdfDoc, IEnumerable<GuestRating> reviews)
        {
            var titleFont = new PdfText.Font(PdfText.Font.FontFamily.HELVETICA, 16, PdfText.Font.BOLD, BaseColor.BLACK);

            pdfDoc.Add(new PdfText.Paragraph(" "));
            pdfDoc.Add(new PdfText.Paragraph("Detailed Ratings Distribution", titleFont));
            pdfDoc.Add(new PdfText.Paragraph(" "));

            byte[] chartImageBytes = _chartService.GenerateRatingsPieCharts(reviews);
            if (chartImageBytes != null)
            {
                PdfText.Image chartImage = PdfText.Image.GetInstance(chartImageBytes);
                chartImage.ScaleToFit(500f, 350f);
                chartImage.Alignment = PdfText.Image.ALIGN_CENTER;
                pdfDoc.Add(chartImage);
            }
        }
        private PdfPCell CreateHeaderCell(string text, PdfText.Font font)
        {
            return new PdfPCell(new PdfText.Phrase(text, font))
            {
                BackgroundColor = new BaseColor(240, 240, 240),
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 5
            };
        }
        private PdfPCell CreateDataCell(string text)
        {
            return new PdfPCell(new PdfText.Phrase(text))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 5
            };
        }
    }
}
