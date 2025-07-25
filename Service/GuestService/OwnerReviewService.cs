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
        private readonly ReservationRepository _reservationRepository;
        private readonly OwnerReviewRepository _reviewRepository;

        public OwnerReviewService(ReservationRepository reservationRepository, OwnerReviewRepository ratingRepository)
        {
            _reservationRepository = reservationRepository;
            _reviewRepository = ratingRepository;
        }

        public void AddRating(int reservationId, int cleanliness, int ownerBehavior, string comment, List<Image> imagePaths)
        {
            var reservation = _reservationRepository.GetById(reservationId);

            if (reservation == null)
                throw new Exception("Reservation does not exist.");

            if (DateTime.Now < reservation.EndDate)
                throw new Exception("Stay has not yet ended.");

            if ((DateTime.Now - reservation.EndDate).TotalDays > 5)
                throw new Exception("Rating period has expired (more than 5 days after stay).");

            if (_reviewRepository.ExistsForReservation(reservationId))
                throw new Exception("Rating already submitted for this reservation.");

            var rating = new Model.OwnerReview
            {
                ReservationId = reservationId,
                Cleanliness = cleanliness,
                OwnerBehavior = ownerBehavior,
                Comment = comment,
                Images = imagePaths,
                ReviewDate = DateTime.Now
            };

            _reviewRepository.Save(rating);
        }
    }
}
