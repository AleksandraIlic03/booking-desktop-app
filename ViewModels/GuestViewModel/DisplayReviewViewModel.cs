using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Service.GuestService;
using BookingApp.Service.OwnerService;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Model;
using System.ComponentModel;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayReviewViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<GuestReviewDTO> AllReviews { get; private set; }
        public ObservableCollection<GuestReviewDTO> PendingReviews { get; private set; }
        public ObservableCollection<GuestReviewDTO> CompletedReviews { get; private set; }

        private readonly GuestRatingService _reviewService;
        private readonly ReservationService _reservationService;
        private readonly OwnerReviewService _ownerReviewService;

        private readonly AccommodationRepository _accommodationRepository;
        private readonly UserRepository _userRepository;
        private readonly ImageRepository _imageRepository;

        private readonly User _user;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public DisplayReviewViewModel(User user)
        {
            _user = user;

            _imageRepository = new ImageRepository();
            _userRepository = new UserRepository();
            _accommodationRepository = new AccommodationRepository();

            _reviewService = new GuestRatingService();
            _reservationService = new ReservationService();
            _ownerReviewService = new OwnerReviewService();


            PendingReviews = new ObservableCollection<GuestReviewDTO>();
            CompletedReviews = new ObservableCollection<GuestReviewDTO>();
            AllReviews = new ObservableCollection<GuestReviewDTO>();

            LoadReviews();
            ShowAll();
        }

        private void LoadReviews()
        {
            PendingReviews.Clear();
            CompletedReviews.Clear();

            int guestId = _user.Id;

            var allAccommodations = _accommodationRepository.GetAll().ToDictionary(a => a.Id);

            var reservations = _reservationService.GetAll()
                .Where(r => r.GuestId == guestId && r.EndDate < DateTime.Now)
                .ToList();

            foreach (var reservation in reservations)
            {
                // Proveravamo da li je gost već ocenio vlasnika
                var ownerReview = _ownerReviewService.GetAll()
                    .FirstOrDefault(gr => gr.ReservationId == reservation.Id && gr.GuestId == guestId);

                if (!allAccommodations.TryGetValue(reservation.AccommodationId, out var accommodation)) continue;

                accommodation.Images = _imageRepository.GetByAccommodationId(accommodation.Id);
                accommodation.CurrentImageIndex = 0;

                if (ownerReview == null)
                {
                    // Pending review
                    PendingReviews.Add(new GuestReviewDTO
                    {
                        Accommodation = accommodation,
                        Reservation = reservation
                    });
                }
                else
                {
                    // Completed review
                    var guestRating = _reviewService.GetByGuestId(guestId)
                        .FirstOrDefault(gr => gr.StayId == reservation.Id);

                    if (guestRating != null)
                    {
                        CompletedReviews.Add(new GuestReviewDTO
                        {
                            Id = guestRating.Id,
                            Accommodation = accommodation,
                            Cleanliness = (int)guestRating.Cleanliness,
                            RuleRespect = (int)guestRating.RuleRespect,
                            Comment = guestRating.Comment,
                            Reservation = reservation
                        });
                    }
                }
            }
        }

        // Univerzalna metoda za filtriranje
        private void ShowReviews(IEnumerable<GuestReviewDTO> reviews)
        {
            AllReviews.Clear();
            foreach (var r in reviews.OrderByDescending(r => r.Id))
                AllReviews.Add(r);
            OnPropertyChanged(nameof(AllReviews));
        }

        public void ShowAll() => ShowReviews(PendingReviews.Concat(CompletedReviews));
        public void ShowPending() => ShowReviews(PendingReviews);
        public void ShowCompleted() => ShowReviews(CompletedReviews);
    }
}
