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
using BookingApp.Model.GuestModel;
using System.ComponentModel;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayReservationsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ReservationADTO> AllReservations { get; private set; }
       
        private AccommodationRepository _accommodationRepository;
        private ImageRepository _imageRepository;

        private ReservationService _reservationService;

        private readonly User _user;

        public DisplayReservationsViewModel(User user)
        {
            _user = user;

            AllReservations = new ObservableCollection<ReservationADTO>();

            _accommodationRepository = new AccommodationRepository();
            _imageRepository = new ImageRepository();

            _reservationService = new ReservationService();


            LoadReservations();
            ShowReservations();

        }

        public void LoadReservations()
        {
            AllReservations.Clear();

            List<Reservation> reservations = _reservationService.GetReservationsByGuestId(_user.Id);


            foreach (var reservation in reservations)
            {
                var accommodation = _accommodationRepository.GetById(reservation.AccommodationId);
                accommodation.Images = _imageRepository.GetByAccommodationId(accommodation.Id);
                accommodation.CurrentImageIndex = 0;

                AllReservations.Add(new ReservationADTO
                {
                    Id = reservation.Id,
                    GuestId = reservation.GuestId,
                    Accommodation = accommodation,
                    StartDate = reservation.StartDate,
                    NumberOfGuests = reservation.NumberOfGuests,
                    NumberOfNights = reservation.NumberOfNights,
                    CanChangeDates = reservation.CanChangeDates,
                    EndDate = reservation.EndDate
                });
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
