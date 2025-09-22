using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using BookingApp.Utill.OwnerUtill;
using System;
using System.ComponentModel;
using System.Windows.Input;
using BookingApp.Model;
using System.Linq;
using System.Windows;

namespace BookingApp.ViewModels.OwnerViewModels
{
    public class ReportsViewModel : INotifyPropertyChanged
    {
        private readonly OwnerReportService _reportService;
        private readonly User _user;

        public ReportsViewModel(User user)
        {
            _user = user;
            _reportService = new OwnerReportService(
                new AccommodationRepository(),
                new OwnerReviewRepository(),
                new ReservationRepository());

            GeneratePdfReportCommand = new SimpleRelayCommand(o => GeneratePdfReport(GeneratePdfReport));
        }

        public ICommand GeneratePdfReportCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        private void GeneratePdfReport(object parameter)
        {
            var data = _reportService.GetAverageRatingsForOwner(_user.Id);

            if (data == null || !data.Any())
            {
                MessageBox.Show("Nema ocena za vaše smeštaje.");
                return;
            }

            PdfReportGeneratorQuest.CreateProfessionalAverageRatingsReport(data, _user.Username);
        }

    }
}
