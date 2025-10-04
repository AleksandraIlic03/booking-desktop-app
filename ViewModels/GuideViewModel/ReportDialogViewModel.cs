using BookingApp.Repository.GuideRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.ViewModels
{
    public class ReportDialogViewModel : INotifyPropertyChanged
    {
        private readonly TourRepository _tourRepository;

        private DateTime _startDate = DateTime.Now.AddDays(-7);
        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); }
        }

        private DateTime _endDate = DateTime.Now;
        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); }
        }

        public RelayCommand<object> GenerateReportCommand { get; }

        public ReportDialogViewModel(TourRepository tourRepository)
        {
            _tourRepository = tourRepository;
            GenerateReportCommand = new RelayCommand<object>(GenerateReport);
        }

        private void GenerateReport(object obj)
        {
            var tours = _tourRepository.GetAll();
            if (tours == null || tours.Count == 0)
            {
                MessageBox.Show("Nema dostupnih tura za izveštaj.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                TourReportGenerator.GenerateToursReport(tours, StartDate, EndDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom generisanja izveštaja: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
