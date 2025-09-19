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
                (IsInvalid: reservation == null, Message: "Reservation does not exist."),
                (IsInvalid: reservation != null && DateTime.Now < reservation.EndDate, Message: "Stay has not yet ended."),
                (IsInvalid: reservation != null && (DateTime.Now - reservation.EndDate).TotalDays > 5, Message: "Rating period expired."),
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



    }
}
