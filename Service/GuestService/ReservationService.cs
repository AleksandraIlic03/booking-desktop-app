using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service.GuestService
{
    public class ReservationService
    {
        private readonly IReservationRepository _reservationRepository = new ReservationRepository();

        public ReservationService()
        {
            _reservationRepository = new ReservationRepository();
        }

       
        public List<Reservation> GetReservationsForAccommodation(int accommodationId)
        {
            return _reservationRepository.GetAll()
                .Where(r => r.AccommodationId == accommodationId)
                .ToList();
        }

        public Reservation GetReservationById(int reservationId)
        {
            return _reservationRepository.GetById(reservationId);
        }

        public List<Reservation> GetAll()
        {
            return _reservationRepository.GetAll();
        }

        public void UpdateCanChangeDates(int reservationId)
        {
            var reservation = GetReservationById(reservationId);
            if (reservation == null) return;

            reservation.CanChangeDates = false;

            _reservationRepository.Update(reservation);

        }

        public List<Reservation> GetReservationsByGuestId(int guestId)
        {
            return _reservationRepository.GetAll()
                .Where(r => r.GuestId == guestId)
                .ToList();
        }

        public bool IsAvailable(Accommodation accommodation, DateTime startDate, int numberOfNights)
        {
            var existingReservations = GetReservationsForAccommodation(accommodation.Id);

            var requestedDates = Enumerable.Range(0, numberOfNights)
                                           .Select(i => startDate.AddDays(i))
                                           .ToHashSet();

            foreach (var reservation in existingReservations)
            {
                var reservedDates = reservation.ReservedDates;
                if (reservedDates.Any(d => requestedDates.Contains(d)))
                    return false; 
            }

            return true;
        }

      
        public List<DateTime> FindAvailableStartDates(Accommodation accommodation, DateTime searchStart, DateTime searchEnd, int stayLength)
        {
            var availableDates = new List<DateTime>();

            if (stayLength < accommodation.MinReservationDays)
                return availableDates;

            for (DateTime current = searchStart; current.AddDays(stayLength) <= searchEnd; current = current.AddDays(1))
            {
                if (IsAvailable(accommodation, current, stayLength))
                    availableDates.Add(current);
            }

            return availableDates;
        }

       
        public bool MakeReservation(int guestId, Accommodation accommodation, DateTime startDate, int numberOfNights, int numberOfGuests)
        {
            if (numberOfGuests > accommodation.MaxGuests || numberOfNights < accommodation.MinReservationDays)
                return false;

            if (!IsAvailable(accommodation, startDate, numberOfNights))
                return false;

            var reservation = new Reservation
            {
                Id = _reservationRepository.NextId(),
                GuestId = guestId,
                AccommodationId = accommodation.Id,
                StartDate = startDate,
                NumberOfNights = numberOfNights,
                NumberOfGuests = numberOfGuests
            };

            _reservationRepository.Add(reservation);
            return true;
        }
    }
}
