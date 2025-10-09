using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Service.OwnerService;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service.GuestService
{
    public class OwnerReviewService
    {
        IReservationRepository _reservationRepository = new ReservationRepository();
        IOwnerReviewRepository _reviewRepository = new OwnerReviewRepository();
        AccommodationService _accommodationService = new AccommodationService();
        GuestRatingService _reviewService = new GuestRatingService();

        public OwnerReviewService()
        {
            _reservationRepository = new ReservationRepository();
            _reviewRepository = new OwnerReviewRepository();
        }

        public void AddRating(OwnerReviewDTO reviewDto)
        {
            var reservation = _reservationRepository.GetById(reviewDto.ReservationId);

            var error = new[]
            {
                (IsInvalid: _reviewRepository.ExistsForReservation(reviewDto.ReservationId), Message: "Rating already submitted.")
            }.FirstOrDefault(x => x.IsInvalid).Message;

            if (error != null) throw new Exception(error);

            _reviewRepository.Save(reviewDto.ToEntity());
        }
        public List<OwnerReview> GetAll()
        {
            return _reviewRepository.GetAll();
        }

        public List<OwnerReview> GetReviewsByAccommodationId(int accommodationId)
        {
            var reviews = _reviewRepository.GetAll();

            return reviews
                .Where(r => r.AccommodationId == accommodationId)
                .ToList();
        }
        public OwnerReview GetByGuestAndReservation(int guestId, int reservationId)
        {
            return GetAll()
                .FirstOrDefault(gr => gr.ReservationId == reservationId && gr.GuestId == guestId);
        }

        public (List<GuestReviewDTO> Pending, List<GuestReviewDTO> Completed) LoadReviewsForGuest(
            int userId,
            List<Reservation> completedReservations)
        {
            var pendingReviews = new List<GuestReviewDTO>();
            var completedReviews = new List<GuestReviewDTO>();

            foreach (var reservation in completedReservations)
            {
                ProcessReservationReview(reservation, userId, pendingReviews, completedReviews);
            }

            return (pendingReviews, completedReviews);
        }

        private void ProcessReservationReview(
            Reservation reservation,
            int userId,
            List<GuestReviewDTO> pendingReviews,
            List<GuestReviewDTO> completedReviews)
        {
            var accommodation = _accommodationService.GetAccommodationWithImages(reservation.AccommodationId);
            var ownerReview = GetByGuestAndReservation(userId, reservation.Id);

            if (ownerReview == null)
            {
                AddPendingReviewIfEligible(reservation, accommodation, pendingReviews);
            }
            else
            {
                AddCompletedReviewIfExists(reservation, userId, accommodation, completedReviews);
            }
        }

        private void AddPendingReviewIfEligible(
            Reservation reservation,
            Accommodation accommodation,
            List<GuestReviewDTO> pendingReviews)
        {
            if (_reviewService.IsPendingReview(reservation))
            {
                pendingReviews.Add(GuestReviewDTO.From(reservation, accommodation));
            }
        }

        private void AddCompletedReviewIfExists(
            Reservation reservation,
            int userId,
            Accommodation accommodation,
            List<GuestReviewDTO> completedReviews)
        {
            var completedReview = _reviewService.GetCompletedReview(reservation, accommodation, userId);
            if (completedReview != null)
            {
                completedReviews.Add(completedReview);
            }
        }

    }
}
