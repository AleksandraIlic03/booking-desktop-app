using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Service.GuestService;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using System.ComponentModel;
using BookingApp.Service.OwnerService;
using System.Windows;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayReservationsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<AccommodationReservationDTO> AllReservations { get; set; } = new();
        public ObservableCollection<AccommodationReservationDTO> PastReservations { get; set; } = new();
        public ObservableCollection<AccommodationReservationDTO> UpcomingReservations { get; set; } = new();
        public ObservableCollection<AccommodationReservationDTO> OngoingReservations { get; set; } = new();

        private AccommodationService _accommodationService = new AccommodationService();
        private ReservationService _reservationService = new ReservationService();

        private readonly User _user;

        public DisplayReservationsViewModel(User user)
        {
            _user = user;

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
            {
                AllReservations.Add(r);
            }

            OnPropertyChanged(nameof(AllReservations));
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
