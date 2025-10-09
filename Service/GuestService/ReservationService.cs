using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Repository.GuestRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Service.OwnerService;
using BookingApp.Service.GuestService.Helper;

namespace BookingApp.Service.GuestService
{
    public class ReservationService
    {
        private readonly IReservationRepository _reservationRepository = ReservationRepository.GetInstance();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        public List<Reservation> GetForAccommodation(int accommodationId)
        {

            return _reservationRepository.GetAll()
                .Where(r => r.AccommodationId == accommodationId)
                .ToList();
        }
        public List<Reservation> GetCompletedGuestReservations(int guestId)
        {
            return GetAll()
                .Where(r => r.GuestId == guestId && r.EndDate < DateTime.Now)
                .ToList();
        }
        public Reservation GetReservationById(int reservationId)
        {
            return _reservationRepository.GetById(reservationId);
        }
        public Accommodation GetAccommodatioById(int id)
        {
            return _accommodationService.GetAccommodationWithImages(id);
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
            _reservationRepository.Refresh();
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
            return ValidationHelper.ValidateSearchParameters(parameters);
        }

    }
}
