using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace BookingApp.ViewModels.OwnerViewModels
{
    public class GuestRatingViewModel : INotifyPropertyChanged
    {
        private readonly User _user;
        private readonly OwnerGuestRatingService _service;
        public ObservableCollection<ReservationDTO> PendingReservations { get; set; } = new();
        public ObservableCollection<OwnerReviewViewModel> OwnerReviews { get; set; } = new();
        public GuestRatingViewModel(User user)
        {
            _user = user;
            _service = new OwnerGuestRatingService(
                new ReservationRepository(),
                new GuestRatingRepository(),
                new AccommodationRepository(),
                new UserRepository(),
                new OwnerReviewRepository()
            );
            LoadPendingReservations();
            LoadReviewedReservations();
        }
        private void LoadPendingReservations()
        {
            var reservations = _service.GetPendingReservations(_user);
            PendingReservations = new ObservableCollection<ReservationDTO>(reservations);
            OnPropertyChanged(nameof(PendingReservations));
        }
        private void LoadReviewedReservations()
        {
            var reviews = _service.GetReviewedReservations(_user);
            OwnerReviews = new ObservableCollection<OwnerReviewViewModel>(reviews);
            OnPropertyChanged(nameof(OwnerReviews));
        }
        public OwnerReviewViewModel SaveRating(ReservationDTO dto)
        {
            var reviewVm = _service.SaveGuestRating(_user, dto);

          
            PendingReservations.Remove(dto);
            OnPropertyChanged(nameof(PendingReservations));

           
            if (reviewVm != null)
                OwnerReviews.Add(reviewVm);

            return reviewVm;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
