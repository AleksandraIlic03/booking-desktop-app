using System;
using BookingApp.DTO.GuestDTO;
using System.Windows.Input;
using BookingApp.Service.GuestService;
using BookingApp.Utill;
using BookingApp.Service.OwnerService;
using BookingApp.Model;
using System.ComponentModel;

namespace BookingApp.ViewModels.GuestViewModel
{
    class ChangeDatesViewModel : INotifyPropertyChanged
    {
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly RescheduleRequestService _rescheduleService = new RescheduleRequestService();
        public Action NavigateToReservations { get; set; }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }
        private RescheduleRequestDTO _request;
        public RescheduleRequestDTO NewRequest
        {
            get => _request;
            set
            {
                _request = value;
                OnPropertyChanged(nameof(NewRequest));
            }
        }
        private readonly User _user;
        public ICommand SubmitRequestCommand => new RelayCommand<object>(_ => SubmitRequest());
        public ICommand PreviousImagesCommand => new RelayCommand<object>(_ => PreviousImage());
        public ICommand NextImagesCommand => new RelayCommand<object>(_ => NextImage());

        public ChangeDatesViewModel(User user, int reservationId)
        {
            _user = user;
            NewRequest = new RescheduleRequestDTO
            {
                NewStartDate = DateTime.Today,
                NewEndDate = DateTime.Today
            };
            LoadReservation(reservationId);
        }
        private void LoadReservation(int reservationId)
        {
            NewRequest.Reservation = _reservationService.GetReservationById(reservationId);
            var acc = _reservationService.GetAccommodatioById(NewRequest.Reservation.AccommodationId);
            NewRequest.Accommodation = AccommodationDTOGuest.FromModel(acc);
            NewRequest.GuestId = _user.Id;
        }
        private void SubmitRequest()
        {
            string error = null;
            if (!_rescheduleService.ValidateDates(NewRequest.Accommodation, NewRequest, out error))
            {
                StatusMessage = error;
                return;
            }
            _rescheduleService.SaveRequest(NewRequest);

            NavigateToReservations?.Invoke();
        }
        public void ResetForm()
        {
            NewRequest.NewStartDate = DateTime.Today;
            NewRequest.NewEndDate = DateTime.Today;
            StatusMessage = string.Empty;
        }
        private void PreviousImage()
        {
            if (NewRequest.Accommodation.CurrentImageIndex > 0)
                NewRequest.Accommodation.CurrentImageIndex--;
        }
        private void NextImage()
        {
            if (NewRequest.Accommodation.CurrentImageIndex + 3 < NewRequest.Accommodation.Images.Count)
                NewRequest.Accommodation.CurrentImageIndex++;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
