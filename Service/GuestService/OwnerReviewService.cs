using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace BookingApp.Service.GuestService
{
    public class OwnerReviewService
    {
        IReservationRepository _reservationRepository = new ReservationRepository();
        IOwnerReviewRepository _reviewRepository = new OwnerReviewRepository();

        public OwnerReviewService(IReservationRepository reservationRepository, IOwnerReviewRepository ratingRepository)
        {
            _reservationRepository = reservationRepository;
            _reviewRepository = ratingRepository;
        }

        public void AddRating(OwnerReviewDTO reviewDto)
        {
            var reservation = _reservationRepository.GetById(reviewDto.ReservationId);
            if (reservation == null)
                throw new Exception("Reservation does not exist.");
            if (DateTime.Now < reservation.EndDate)
                throw new Exception("Stay has not yet ended.");
            if ((DateTime.Now - reservation.EndDate).TotalDays > 5)
                throw new Exception("Rating period expired.");
            if (_reviewRepository.ExistsForReservation(reviewDto.ReservationId))
                throw new Exception("Rating already submitted.");

            var review = new OwnerReview
            {
                ReservationId = reviewDto.ReservationId,
                Cleanliness = reviewDto.Cleanliness,
                OwnerBehavior = reviewDto.OwnerBehavior,
                Comment = reviewDto.Comment,
                Images = reviewDto.Images,
                ReviewDate = DateTime.Now,
                GuestId = reviewDto.GuestId,
                OwnerId = reviewDto.OwnerId
            };

            _reviewRepository.Save(review);
        }

        public List<OwnerReview> GetAll()
        {
            return _reviewRepository.GetAll();
        }





    }
}
