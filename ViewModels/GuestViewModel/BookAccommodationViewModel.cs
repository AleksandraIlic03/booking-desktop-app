using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository;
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
        private readonly InProgressRepository _inProgressRepository = new InProgressRepository();
        UserRepository _userRepository = new UserRepository();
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

        public ICommand PreviousImagesCommand { get; }
        public ICommand NextImagesCommand { get; }
        public BookAccommodationViewModel(Accommodation accommodation, User user, bool last)
        {
            var saved = _inProgressRepository.LoadLast(user.Id);
            if (saved != null && saved.GuestId == user.Id && last)
                CurrentReservation = saved;
            else
            {
                CurrentReservation.GuestId = user.Id;
                CurrentReservation.StartDate = DateTime.Today;
                CurrentReservation.EndDate = DateTime.Today.AddDays(30);
            }

            CurrentReservation.Id = 0; // obican search
            CurrentReservation.Accommodation = AccommodationDTOGuest.FromModel(accommodation);
            user.LastViewedAccommodationId = accommodation.Id;
            _userRepository.Update(user);

            CheckDatesCommand = new RelayCommand<object>(_ => CheckDates());
            ConfirmReservationCommand = new RelayCommand<object>(_ => ConfirmReservation());
            RefreshCommand = new RelayCommand<object>(_ => Refresh());
            SelectAvailableDateCommand = new RelayCommand<String>(date =>
            {
                SelectDate(date);
                CurrentReservation.SelectedDate = date;
                SaveProgress();
            });
            PreviousImagesCommand = new RelayCommand<object>(PreviousImages);
            NextImagesCommand = new RelayCommand<object>(NextImages);
        }

        private void PreviousImages(object parameter)
        {
            if (CurrentReservation.Accommodation.CurrentImageIndex > 0)
            {
                CurrentReservation.Accommodation.CurrentImageIndex--;
            }
        }

        private void NextImages(object parameter)
        {
            if (CurrentReservation.Accommodation.CurrentImageIndex + 3 < CurrentReservation.Accommodation.Images.Count)
            {
                CurrentReservation.Accommodation.CurrentImageIndex++;
            }
        }
        private void SaveProgress()
        {
            _inProgressRepository.Delete(CurrentReservation.GuestId);
            CurrentReservation.Id = 1;
            _inProgressRepository.Add(AccommodationReservationDTO.FromDTO(CurrentReservation));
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
            _inProgressRepository.Delete(CurrentReservation.GuestId);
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
