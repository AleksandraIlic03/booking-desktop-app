using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service
{
    public class ReservationService
    {
        private readonly ReservationRepository _reservationRepository;

        public ReservationService()
        {
            _reservationRepository = new ReservationRepository();
        }

        /// <summary>
        /// Vraća sve rezervacije za dati smeštaj.
        /// </summary>
        public List<Reservation> GetReservationsForAccommodation(int accommodationId)
        {
            return _reservationRepository.GetAll()
                .Where(r => r.AccommodationId == accommodationId)
                .ToList();
        }

        /// <summary>
        /// Proverava da li je smeštaj slobodan za željeni period.
        /// </summary>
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
                    return false; // Preklapanje datuma
            }

            return true;
        }

        /// <summary>
        /// Vraća sve datume unutar zadatog opsega kada je smeštaj slobodan za određeni broj dana.
        /// </summary>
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
