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

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayReviewViewModel 
    {
        private readonly GuestRatingService _reviewService;
        private readonly ReservationService _reservationService;

        private readonly OwnerReviewService _ownerReviewService;
        private readonly IReservationRepository _reservationRepository;
        private readonly IOwnerReviewRepository _ownerReviewRepository;
        private readonly AccommodationRepository _accommodationRepository;
        private readonly GuestRatingRepository _guestRatingRepository;
        private UserRepository _userRepository = new UserRepository();
        private readonly ImageRepository _imageRepository;

        public ObservableCollection<GuestReviewDTO> AllReviews { get; set; }
        public ObservableCollection<GuestReviewDTO> PendingReviews { get; set; }
        public ObservableCollection<GuestReviewDTO> CompletedReviews { get; set; }

        private readonly User _user;


        public DisplayReviewViewModel(User user)
        {
            _reservationRepository = new ReservationRepository();
            _accommodationRepository = new AccommodationRepository();
            _guestRatingRepository = new GuestRatingRepository();
            _imageRepository = new ImageRepository();
            _ownerReviewRepository = new OwnerReviewRepository();

            _user = user;

            _reviewService = new GuestRatingService(_reservationRepository, _guestRatingRepository, _accommodationRepository, _userRepository);
            _reservationService = new ReservationService();
            _ownerReviewService = new OwnerReviewService(_reservationRepository, _ownerReviewRepository);

            PendingReviews = new ObservableCollection<GuestReviewDTO>();
            CompletedReviews = new ObservableCollection<GuestReviewDTO>();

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

            var reservations = _reservationRepository.GetAll()
                .Where(r => r.GuestId == guestId && r.EndDate < DateTime.Now)
                .ToList();

            foreach (var reservation in reservations)
            {
                // Proveravamo da li je gost već ocenio vlasnika za ovu rezervaciju
                var ownerReview = _ownerReviewService.GetAll()
                    .FirstOrDefault(gr => gr.ReservationId == reservation.Id && gr.GuestId == guestId);

                // Ako nije ocenio, dodajemo u PendingReviews
                if (ownerReview == null)
                {
                    var accommodation = _accommodationRepository.GetById(reservation.AccommodationId);
                    accommodation.Images = _imageRepository.GetByAccommodationId(accommodation.Id);
                    accommodation.CurrentImageIndex = 0; // postavljamo prvu sliku 
                    PendingReviews.Add(new GuestReviewDTO
                    {
                        Accommodation = accommodation,
                        Reservation = reservation
                    });
                }
                else
                {
                    // Ako je već ocenio, učitavamo recenziju vlasnika za ovu rezervaciju
                    var _guestRating = _guestRatingRepository.GetByGuestId(guestId)
                        .FirstOrDefault(gr => gr.StayId == reservation.Id);

                    if (_guestRating != null)
                    {
                        var accommodation = _accommodationRepository.GetById(reservation.AccommodationId);
                        accommodation.Images = _imageRepository.GetByAccommodationId(accommodation.Id);
                        accommodation.CurrentImageIndex = 0; // postavljamo prvu sliku 
                        CompletedReviews.Add(new GuestReviewDTO
                        {
                            Accommodation = accommodation,
                            Cleanliness = (int)_guestRating.Cleanliness,
                            RuleRespect = (int)_guestRating.RuleRespect,
                            Comment = _guestRating.Comment, 
                            Reservation = reservation
                        });
                    }
                }
            }
        }

        public void ShowAll()
        {
            AllReviews.Clear();
            foreach (var r in PendingReviews) AllReviews.Add(r);
            foreach (var r in CompletedReviews) AllReviews.Add(r);
        }

        public void ShowPending()
        {
            AllReviews.Clear();
            foreach (var r in PendingReviews) AllReviews.Add(r);
        }

        public void ShowCompleted()
        {
            AllReviews.Clear();
            foreach (var r in CompletedReviews) AllReviews.Add(r);
        }

        


    }
}
