using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Repository.GuestRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Model;
using BookingApp.Service.OwnerService;

namespace BookingApp.Service.GuestService
{
    public class ReservationService
    {
        private readonly IReservationRepository _reservationRepository = new ReservationRepository();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        public ReservationService() {}

        private List<Reservation> GetReservationsByFilter(Func<Reservation, bool> filter)
        {
            return _reservationRepository.GetAll().Where(filter).ToList();
        }
        public List<Reservation> GetReservationsByGuestId(int guestId)
        {
            return GetReservationsByFilter(r => r.GuestId == guestId);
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
        public bool IsAvailable(Accommodation accommodation, DateTime startDate, int numberOfNights)
        {
            var existingReservations = _reservationRepository.GetForAccommodation(accommodation.Id);

            var requestedDates = Enumerable.Range(0, numberOfNights)
                                           .Select(i => startDate.AddDays(i))
                                           .ToHashSet();

            return !existingReservations.Any(reservation =>
                reservation.ReservedDates.Any(requestedDates.Contains));
        }
        public bool MakeReservation(int guestId, ReservationADTO dto)
        {
            _reservationRepository.Add(ReservationADTO.FromDTO(dto));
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
        public Accommodation GetAccommodatioById(int id)
        {
            var acc = _accommodationService.GetById(id);
            _accommodationService.LoadImages(acc);
            return acc;
        }
    }
}
