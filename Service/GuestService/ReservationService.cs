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
        public List<Reservation> GetReservationsByGuestId(int guestId)
        {
            return _reservationRepository.GetAll().Where(r => r.GuestId == guestId).ToList();
        }
        public Reservation GetReservationById(int reservationId)
        {
            return _reservationRepository.GetById(reservationId);
        }
        public Accommodation GetAccommodatioById(int id)
        {
            var acc = _accommodationService.GetById(id);
            _accommodationService.LoadImages(acc);
            return acc;
        }
        public List<Reservation> GetAll()
        {
            return _reservationRepository.GetAll();
        }
        public void UpdateCanChangeDates(int reservationId)
        {
            var reservation = GetReservationById(reservationId);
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
        public bool MakeReservation(AccommodationReservationDTO dto)
        {
            _reservationRepository.Add(AccommodationReservationDTO.FromDTO(dto));
            return true;
        }
        public List<DateTime> FindAvailableStartDates(AccommodationReservationDTO dto)
        {
            var availableDates = new List<DateTime>();

            var searchStart = dto.StartDate;
            var searchEnd = dto.EndDate;
            int stayLength = dto.NumberOfNights;
            if (stayLength < dto.Accommodation.MinReservationDays)
                return availableDates;

            for (DateTime current = searchStart; current.AddDays(stayLength) <= searchEnd; current = current.AddDays(1))
            {
                if (IsAvailable(dto.Accommodation, current, stayLength))
                    availableDates.Add(current);
            }

            return availableDates;
        }
    }
}
