using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Service.GuestService;
using BookingApp.Service.OwnerService;
using BookingApp.Model;
using System.ComponentModel;
using BookingApp.Model.GuestModel;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayReviewViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<GuestReviewDTO> AllReviews { get; private set; } = new();
        public ObservableCollection<GuestReviewDTO> PendingReviews { get; private set; } = new();
        public ObservableCollection<GuestReviewDTO> CompletedReviews { get; private set; } = new();

        private readonly GuestRatingService _reviewService = new GuestRatingService();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly OwnerReviewService _ownerReviewService = new OwnerReviewService();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly User _user;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        public DisplayReviewViewModel(User user)
        {
            _user = user;

            LoadReviews();
            ShowAll();
        }
        public void LoadReviews()
        {
            ClearReviews();

            var accommodations = _accommodationService.GetAll().ToDictionary(a => a.Id);
            var reservations = _reservationService.GetAll()
                .Where(IsGuestReservation)
                .ToList();

            foreach (var reservation in reservations)
            {
                if (!accommodations.TryGetValue(reservation.AccommodationId, out var accommodation)) continue;
                _accommodationService.LoadImages(accommodation);

                var ownerReview = _ownerReviewService.GetAll()
                    .FirstOrDefault(gr => IsReviewByGuest(gr, reservation));
                if (ownerReview == null)
                {
                    if (_reviewService.IsPendingReview(reservation))
                    {
                        PendingReviews.Add(GuestReviewDTO.From(reservation, accommodation));
                    }
                }
                else
                {
                    var completedReview = _reviewService.GetCompletedReview(reservation, accommodation, _user.Id);
                    if (completedReview != null)
                    {
                        CompletedReviews.Add(completedReview);
                    }
                }
            }
        }
        private bool IsGuestReservation(Reservation r) => r.GuestId == _user.Id && r.EndDate < DateTime.Now;
        private bool IsReviewByGuest(OwnerReview review, Reservation r) => review.ReservationId == r.Id && review.GuestId == _user.Id;
        private void ClearReviews()
        {
            AllReviews.Clear();
            PendingReviews.Clear();
            CompletedReviews.Clear();
        }
        // Univerzalna metoda za filtriranje
        private void ShowReviews(IEnumerable<GuestReviewDTO> reviews)
        {
            AllReviews.Clear();
            foreach (var r in reviews.OrderByDescending(r => r.Id))
                AllReviews.Add(r);
        }
        public void ShowAll() => ShowReviews(PendingReviews.Concat(CompletedReviews));
        public void ShowPending() => ShowReviews(PendingReviews);
        public void ShowCompleted() => ShowReviews(CompletedReviews);
    }
}
