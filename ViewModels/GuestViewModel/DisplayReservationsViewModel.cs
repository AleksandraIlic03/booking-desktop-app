using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Service.GuestService;
using BookingApp.Model;
using System.ComponentModel;
using BookingApp.Service.OwnerService;
using System.Windows.Input;
using BookingApp.Utill;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayReservationsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<AccommodationReservationDTO> AllReservations { get; set; } = new();
        public ObservableCollection<AccommodationReservationDTO> PastReservations { get; set; } = new();
        public ObservableCollection<AccommodationReservationDTO> UpcomingReservations { get; set; } = new();
        public ObservableCollection<AccommodationReservationDTO> OngoingReservations { get; set; } = new();

        private AccommodationService _accommodationService = new AccommodationService();
        private readonly NotificationService _notificationService = new NotificationService();
        private DisplayReservationService _reservationService = new DisplayReservationService();
        private readonly CancelNotificationService _cancelNotificationService;

        private readonly User _user;
        private AccommodationReservationDTO _selectedReservation;
        private bool _isConfirmationVisible;
        public bool IsConfirmationVisible
        {
            get => _isConfirmationVisible;
            set
            {
                if (_isConfirmationVisible != value)
                {
                    _isConfirmationVisible = value;
                    OnPropertyChanged(nameof(IsConfirmationVisible));
                }
            }
        }
        public ICommand CancelReservationCommand { get; }
        public ICommand ConfirmCancelReservationCommand { get; }
        public ICommand CancelCReservationCommand { get; }
        public DisplayReservationsViewModel(User user)
        {
            _user = user;

            CancelReservationCommand = new RelayCommand<AccommodationReservationDTO>(CancelReservation);
            ConfirmCancelReservationCommand = new RelayCommand<object>(_ => ConfirmCancelReservation());
            CancelCReservationCommand = new RelayCommand<object>(_ => CancelCReservation());
            _cancelNotificationService = new CancelNotificationService(_notificationService);
            LoadReservations();
            ShowAll();
        }
        public void LoadReservations()
        {
            ClearReservations();

            var reservations = _reservationService.GetReservationsByGuestId(_user.Id);
            var accommodations = _accommodationService.GetAll().ToDictionary(a => a.Id);
           
            var categorized = _reservationService.CategorizeReservationsByStatus(reservations, accommodations);

            foreach (var r in categorized["Past"]) PastReservations.Add(r);
            foreach (var r in categorized["Upcoming"]) UpcomingReservations.Add(r);
            foreach (var r in categorized["Ongoing"]) OngoingReservations.Add(r);
        }

        private void ClearReservations()
        {
            AllReservations.Clear();
            PastReservations.Clear();
            UpcomingReservations.Clear();
            OngoingReservations.Clear();
        }
        private void ShowReservations(IEnumerable<AccommodationReservationDTO> reservations)
        {
            AllReservations.Clear();
            foreach (var r in reservations.OrderByDescending(r => r.Id))
                AllReservations.Add(r);
            OnPropertyChanged(nameof(AllReservations));
        }
        private void CancelReservation(AccommodationReservationDTO reservationDTO)
        {
            _selectedReservation = reservationDTO;
            IsConfirmationVisible = true;
        }

        private void ConfirmCancelReservation()
        {
            if (_selectedReservation != null)
            {
                var res  = _reservationService.GetById(_selectedReservation.Id);
                res.IsCancel = true;
                _reservationService.Update(res);
                if (res != null)
                {
                    UpcomingReservations.Remove(_selectedReservation);
                    AllReservations.Remove(_selectedReservation);
                    _cancelNotificationService.NotifyOwnersAboutCancelReservation(res);
                    ShowAll();
                }
            }
            
            _selectedReservation = null;
            IsConfirmationVisible = false;
        }

        private void CancelCReservation()
        {
            _selectedReservation = null;
            IsConfirmationVisible = false;
        }
        public void ShowAll() => ShowReservations(UpcomingReservations.Concat(OngoingReservations).Concat(PastReservations));
        public void ShowUpcoming() => ShowReservations(UpcomingReservations);
        public void ShowOngoing() => ShowReservations(OngoingReservations);
        public void ShowPast() => ShowReservations(PastReservations);

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
