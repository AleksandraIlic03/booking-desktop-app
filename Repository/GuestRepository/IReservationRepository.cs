using BookingApp.Model.GuestModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.GuestRepository
{
    public interface IReservationRepository
    {
        List<Reservation> GetAll();
        void Add(Reservation reservation);
        void Save();
        int NextId();
        void Delete(Reservation reservation);
        void Update(Reservation reservation);
        List<Reservation> GetPendingReviewsByOwner(int ownerId);
        List<Reservation> GetGuestStaysForOwner(int ownerId);
        Reservation GetById(int id);
        List<Reservation> GetForAccommodation(int accommodationId);

    }
}
