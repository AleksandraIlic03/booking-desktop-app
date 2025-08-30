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
        private readonly ReservationService _reservationService;
        private readonly AccommodationRepository _accommodationRepository;
        private readonly RescheduleRequestRepository _rescheduleRequestRepository;
        private ImageRepository _imageRepository;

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

        private DateTime _newStartDate = DateTime.Today;
        public DateTime NewStartDate
        {
            get => _newStartDate;
            set
            {
                _newStartDate = value;
                OnPropertyChanged(nameof(NewStartDate));
            }
        }

        private DateTime _newEndDate = DateTime.Today;
        public DateTime NewEndDate
        {
            get => _newEndDate;
            set
            {
                _newEndDate = value;
                OnPropertyChanged(nameof(NewEndDate));
            }
        }


        private readonly User _user;
        public ICommand SubmitRequestCommand => new RelayCommand<object>(_ => SubmitRequest());
        //public ICommand CancelCommand => new RelayCommand<object>(_ => ResetForm());
        public ICommand PreviousImagesCommand { get; }
        public ICommand NextImagesCommand { get; }

        public ChangeDatesViewModel(User user, int reservationId)
        {
            
            _user = user;

            _reservationService = new ReservationService();
            _accommodationRepository = new AccommodationRepository();
            _rescheduleRequestRepository = new RescheduleRequestRepository();
            _imageRepository = new ImageRepository();


            LoadData(reservationId, _user.Id);

            PreviousImagesCommand = new RelayCommand<object>(_ => PreviousImage());
            NextImagesCommand = new RelayCommand<object>(_ => NextImage());
        }

        private void LoadData(int reservationId, int guestId)
        {
            var reservation = _reservationService.GetReservationById(reservationId);
            if (reservation == null)
            {
                StatusMessage = "Greška: rezervacija nije pronađena.";
                return;
            }

            var accommodation = _accommodationRepository.GetById(reservation.AccommodationId);
            accommodation.Images = _imageRepository.GetByAccommodationId(accommodation.Id);
            accommodation.CurrentImageIndex = 0;

            SelectedReservation = new ReservationADTO
            {
                Id = reservation.Id,
                GuestId = reservation.GuestId,
                Accommodation = accommodation,
                StartDate = reservation.StartDate,
                EndDate = reservation.EndDate,
                NumberOfNights = reservation.NumberOfNights,
                NumberOfGuests = reservation.NumberOfGuests,
            };


        }

        private bool ValidateDates(out string errorMessage)
        {
            if (NewStartDate < DateTime.Today || NewEndDate < DateTime.Today)
            {
                errorMessage = "Dates must be in the future.";
                return false;
            }

            if (NewStartDate > NewEndDate)
            {
                errorMessage = "Start date cannot be after end date.";
                return false;
            }

            int newNumberOfNights = (NewEndDate - NewStartDate).Days;
            if (newNumberOfNights < SelectedReservation.Accommodation.MinReservationDays)
            {
                errorMessage = $"Reservation must be at least {SelectedReservation.Accommodation.MinReservationDays} nights.";
                return false;
            }

            errorMessage = null;
            return true;
        }

        private void SubmitRequest()
        {
            if (SelectedReservation == null)
            {
                StatusMessage = "Nije izabrana rezervacija.";
                return;
            }

            if (!ValidateDates(out string error))
            {
                StatusMessage = error;
                return;
            }

            var request = new RescheduleRequest
            {
                ReservationId = SelectedReservation.Id,
                AccommodationId = SelectedReservation.Accommodation.Id,
                GuestId = _user.Id,
                OldStartDate = SelectedReservation.StartDate,
                OldEndDate = SelectedReservation.StartDate.AddDays(SelectedReservation.NumberOfNights),
                NewStartDate = NewStartDate,
                NewEndDate = NewEndDate,
                RequestDate = DateTime.Now,
                Status = RequestStatus.Pending
            };

            _reservationService.UpdateCanChangeDates(SelectedReservation.Id);

            _rescheduleRequestRepository.Save(request);
            StatusMessage = "Zahtev za promenu datuma je poslat vlasniku.";

            NavigateToReservations?.Invoke();
        }



        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void ResetForm()
        {
            NewStartDate = DateTime.Today;
            NewEndDate = DateTime.Today;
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
    }
}
