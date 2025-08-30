using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using BookingApp.DTO.GuestDTO;
using System.Windows.Input;
using BookingApp.Service.GuestService;
using BookingApp.Utill;
using BookingApp.Service.OwnerService;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Repository;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.View;
using System.Windows;
using System.ComponentModel;
using BookingApp.Model.GuestModel;
using System.Xml.Linq;

namespace BookingApp.ViewModels.GuestViewModel
{
    class ChangeDatesViewModel : INotifyPropertyChanged
    {
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly RescheduleRequestService _rescheduleService = new RescheduleRequestService();

        public Action NavigateToReservations { get; set; }

        private ReservationADTO _selectedReservation;
        public ReservationADTO SelectedReservation
        {
            get => _selectedReservation;
            set
            {
                _selectedReservation = value;
                OnPropertyChanged(nameof(SelectedReservation));
            }
        }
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
        private RequestReservationDTO _request;
        public RequestReservationDTO NewRequest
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
            NewRequest = new RequestReservationDTO
            {
                NewStartDate = DateTime.Today,
                NewEndDate = DateTime.Today
            };
            LoadReservation(reservationId);
        }
        private void LoadReservation(int reservationId)
        {
            var reservation = _reservationService.GetReservationById(reservationId);
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);
            _accommodationService.LoadImages(accommodation);
            _selectedReservation = ReservationADTO.From(reservation, accommodation);
        }
        private void SubmitRequest()
        {
            string error = null;
            if (!_rescheduleService.ValidateDates(SelectedReservation, NewRequest, out error))
            {
                StatusMessage = error;
                return;
            }
            var request = _rescheduleService.CreateRequest(_user, SelectedReservation, NewRequest.NewStartDate, NewRequest.NewEndDate);
            _rescheduleService.SaveRequest(request);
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
            if (SelectedReservation.Accommodation.CurrentImageIndex > 0)
            {
                SelectedReservation.Accommodation.CurrentImageIndex--;
                OnPropertyChanged(nameof(SelectedReservation));
            }
        }
        private void NextImage()
        {
            if (SelectedReservation.Accommodation.CurrentImageIndex + 3 < SelectedReservation.Accommodation.Images.Count)
            {
                SelectedReservation.Accommodation.CurrentImageIndex++;
                OnPropertyChanged(nameof(SelectedReservation));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
