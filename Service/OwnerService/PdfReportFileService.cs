using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Microsoft.Win32;
namespace BookingApp.Service.OwnerService
{
    public static class PdfReportFileService
    {
        public static string ShowSaveDialog(string defaultFileName = "IzvestajProsecneOcene.pdf")
        {
            var dialog = new SaveFileDialog
            {
                Title = "Sačuvaj izveštaj",
                FileName = defaultFileName,
                Filter = "PDF fajl (*.pdf)|*.pdf"
            };
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }
        public static bool EnsureFileIsWritable(string path)
        {
            if (!File.Exists(path)) return true;
            try
            {
                File.Delete(path);
                return true;
            }
            catch
            {
                MessageBox.Show("Fajl je trenutno otvoren. Zatvorite ga i pokušajte ponovo.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
        public static void AskToOpenPdf(string filePath)
        {
            var result = MessageBox.Show("Izveštaj je sačuvan.\nDa li želite da otvorite PDF sada?", "Izveštaj", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;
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
        public static string GetLogoPath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "logo.png");
        }
    }
}
