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

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayReservationsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<AccommodationReservationDTO> AllReservations { get; set; } = new();

        private AccommodationService _accommodationService = new AccommodationService();
        private ReservationService _reservationService = new ReservationService();

        private readonly User _user;

        public DisplayReservationsViewModel(User user)
        {
            _user = user;

            LoadReservations();
            ShowReservations();
        }
        public void LoadReservations()
        {
            AllReservations.Clear();

            var reservations = _reservationService.GetReservationsByGuestId(_user.Id);
            var accommodations = _accommodationService.GetAll().ToDictionary(a => a.Id);
            foreach (var reservation in reservations)
            {
                if (!accommodations.TryGetValue(reservation.AccommodationId, out var accommodation)) continue;
                _accommodationService.LoadImages(accommodation);
                AllReservations.Add(AccommodationReservationDTO.From(reservation, accommodation));
            }
        }
        public void ShowReservations() // prvo prikazujemo poslednje dodatu
        {
            var reservations = AllReservations.Reverse().ToList();
            AllReservations.Clear();
            foreach (var r in reservations.OrderByDescending(r => r.Id))
                AllReservations.Add(r);

            OnPropertyChanged(nameof(AllReservations));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
