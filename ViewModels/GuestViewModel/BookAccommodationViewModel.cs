using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Service.GuestService;
using BookingApp.Utill;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModels
{
    public class BookAccommodationViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private string _errorMessage;
        private string _successMessage;
        public AccommodationReservationDTO CurrentReservation { get; set; } = new AccommodationReservationDTO();
        public ObservableCollection<DateTime> AvailableDates { get; set; } = new ObservableCollection<DateTime>();
        public ObservableCollection<string> AvailableDateRanges { get; set; } = new ObservableCollection<string>();

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }

        public string SuccessMessage
        {
            get => _successMessage;
            set { _successMessage = value; OnPropertyChanged(nameof(SuccessMessage)); }
        }
        public ICommand CheckDatesCommand { get; set; }
        public ICommand ConfirmReservationCommand { get; set; }
        public ICommand RefreshCommand { get; set; }
        public ICommand SelectAvailableDateCommand { get; }
        public BookAccommodationViewModel(Accommodation accommodation, User user)
        {
            CurrentReservation.GuestId = user.Id;
            CurrentReservation.Accommodation = accommodation;
            CurrentReservation.StartDate = DateTime.Today;
            CurrentReservation.EndDate = DateTime.Today.AddDays(30);

            CheckDatesCommand = new RelayCommand<object>(_ => CheckDates());
            ConfirmReservationCommand = new RelayCommand<object>(_ => ConfirmReservation());
            RefreshCommand = new RelayCommand<object>(_ => Refresh());
            SelectAvailableDateCommand = new RelayCommand<String>(date =>
            {
                SelectDate(date);
            });
        }
        private void SelectDate(string date)
        {
            string startDate = date.Split('-')[0];
            CurrentReservation.StartDate = DateTime.Parse(startDate);
        }
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        private void CheckDates()
        {
            ErrorMessage = null;
            SuccessMessage = null;

            if (!ReservationHelper.ValidateDates(CurrentReservation, out string error))
            {
                ErrorMessage = error;
                return;
            }

            var dates = ReservationHelper.GetAvailableDatesWithExtension(CurrentReservation);

            AvailableDates.Clear();
            AvailableDateRanges.Clear();

            foreach (var d in dates)
            {
                AvailableDates.Add(d);
                AvailableDateRanges.Add(GetDateRangeString(d));
            }
        }
        public string GetDateRangeString(DateTime startDate)
        {
            var endDate = startDate.AddDays(CurrentReservation.NumberOfNights);
            return $"{startDate:dd MMM yyyy} - {endDate:dd MMM yyyy}";
        }

        private void ConfirmReservation()
        {
            ErrorMessage = null;
            SuccessMessage = null;

            var acc = CurrentReservation.Accommodation;

            if (!ReservationHelper.TryMakeReservation(CurrentReservation, out string error))
                {
                    ErrorMessage = error;
                    return;
                }
            SuccessMessage = "Reservation successful!";
        }

        private void Refresh()
        {
            CurrentReservation.StartDate = DateTime.Today;
            CurrentReservation.EndDate = DateTime.Today.AddDays(30);
            CurrentReservation.NumberOfNights = 0;
            CurrentReservation.NumberOfGuests = 0;
            AvailableDates.Clear();
            ErrorMessage = null;
            SuccessMessage = null;
        }
    }
}
