using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.GuestRepository
{
    public interface IOwnerReviewRepository
    {
        OwnerReview Save(OwnerReview review);
        bool ExistsForReservation(int reservationId);
        OwnerReview GetByReservationId(int reservationId);
        List<OwnerReview> GetAll();
    }
}
