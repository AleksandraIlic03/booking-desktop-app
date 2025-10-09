using BookingApp.Service.OwnerService;
using System;
using System.IO;
using Microsoft.Win32;
using System.Windows;

namespace BookingApp.Service.GuestService
{
    internal class PdfReportService
    {
        private readonly GuestRatingService _reviewService = new GuestRatingService();
        private readonly GuestReportService _reportService = new GuestReportService();
        public void OpenPdf(string filePath)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open the PDF file.\n{ex.Message}",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public bool HasOwnerReviews(int guestId)
        {
            return _reviewService.GetByGuestId(guestId).Count > 0;
        }

        public string? GetSaveFilePath()
        {
            string reportsFolderPath = GetReportsFolderPath();
            Directory.CreateDirectory(reportsFolderPath);

            var dialog = new SaveFileDialog
            {
                Filter = "PDF file (*.pdf)|*.pdf",
                FileName = "Izvestaj_o_ocenama.pdf",
                InitialDirectory = reportsFolderPath
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        public void CreatePdfReport(Model.User user, string filePath)
        {
            var reviews = _reviewService.GetByGuestId(user.Id);
            _reportService.GeneratePdf(user, reviews, filePath);
        }

        private string GetReportsFolderPath()
        {
            string projectPath = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
            return Path.Combine(projectPath, "Reports");
        }
        public void GeneratePdfReportForUser(Model.User user)
        {
            if (!HasOwnerReviews(user.Id))
            {
                MessageBox.Show("No ratings from the owner.");
                return;
            }

            string? filePath = GetSaveFilePath();
            if (filePath == null) return;

            CreatePdfReport(user, filePath);
            OpenPdf(filePath);
        }

    }
}
