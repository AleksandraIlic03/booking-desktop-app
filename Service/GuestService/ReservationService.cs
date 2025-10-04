using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Repository.GuestRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Service.OwnerService;

namespace BookingApp.Service.GuestService
{
    public class ReservationService
    {
        private readonly IReservationRepository _reservationRepository = new ReservationRepository();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        public List<Reservation> GetForAccommodation(int accommodationId)
        {

            return _reservationRepository.GetAll()
                .Where(r => r.AccommodationId == accommodationId)
                .ToList();
        }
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
        public bool IsAvailable(AccommodationDTOGuest accommodation, DateTime startDate, int numberOfNights)
        {
            var existingReservations = GetForAccommodation(accommodation.Id);

            var requestedDates = Enumerable.Range(0, numberOfNights)
                                           .Select(i => startDate.AddDays(i))
                                           .ToHashSet();

            return !existingReservations
                .Where(r => !r.IsCancel)  // samo aktivne rezervacije blokiraju dane
                .Any(reservation => reservation.ReservedDates.Any(requestedDates.Contains));
        }
        public bool HasAvailableTerm(int accommodationId, DateTime searchStart, DateTime searchEnd, int stayLength)
        {
            if (stayLength <= 0)
                return false;

            var existingReservations = GetForAccommodation(accommodationId)
                .Where(r => !r.IsCancel)
                .ToList();

            for (DateTime current = searchStart; current.AddDays(stayLength) <= searchEnd; current = current.AddDays(1))
            {
                var requestedDates = Enumerable.Range(0, stayLength)
                                               .Select(i => current.AddDays(i))
                                               .ToHashSet();

                bool overlaps = existingReservations.Any(r => r.ReservedDates.Any(requestedDates.Contains));
                if (!overlaps)
                    return true; 
            }

            return false; 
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
            if (stayLength < dto.Accommodation.MinDays)
                return availableDates;

            for (DateTime current = searchStart; current.AddDays(stayLength) <= searchEnd; current = current.AddDays(1))
            {
                if (IsAvailable(dto.Accommodation, current, stayLength))
                    availableDates.Add(current);
            }

            return availableDates;
        }
        public (bool IsValid, string ErrorMessage) ValidateSearchParameters(SearchParametersDTO parameters)
        {
            if (parameters.Guests <= 0)
                return (false, "Please enter the number of guests.");

            if (parameters.Days <= 0)
                return (false, "Please enter the number of nights.");

            if (parameters.StartDate != default && parameters.EndDate != default)
            {
                if (parameters.StartDate > parameters.EndDate)
                    return (false, "Start date cannot be after end date.");

                if ((parameters.EndDate - parameters.StartDate).Days < parameters.Days)
                    return (false, "Number of nights cannot exceed the selected date range.");
            }

            return (true, string.Empty);
        }
        
    }
}
