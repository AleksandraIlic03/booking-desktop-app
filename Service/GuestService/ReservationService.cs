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
        private readonly OwnerReviewRepository _reviewRepository = new OwnerReviewRepository();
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
            if (stayLength < dto.Accommodation.MinDays)
                return availableDates;

            for (DateTime current = searchStart; current.AddDays(stayLength) <= searchEnd; current = current.AddDays(1))
            {
                if (IsAvailable(dto.Accommodation, current, stayLength))
                    availableDates.Add(current);
            }

            return availableDates;
        }
        public Dictionary<string, List<AccommodationReservationDTO>>
        CategorizeReservationsByStatus(IEnumerable<Reservation> reservations, Dictionary<int, Accommodation> accommodations)
        {
            var categorized = new Dictionary<string, List<AccommodationReservationDTO>>
            {
                { "Past", new List<AccommodationReservationDTO>() },
                { "Upcoming", new List<AccommodationReservationDTO>() },
                { "Ongoing", new List<AccommodationReservationDTO>() }
            };

            foreach (var reservation in reservations)
            {
                if (!accommodations.TryGetValue(reservation.AccommodationId, out var accommodation))
                    continue;

                _accommodationService.LoadImages(accommodation);
                var dto = AccommodationReservationDTO.From(reservation, accommodation);
                dto.CanCancel = true;

                var status = GetReservationStatus(reservation);
                if (status != null)
                {
                    dto.Status = status;
                    categorized[status].Add(dto);
                }
            }

            return categorized;
        }

        public Reservation GetById(int id)
        {
            return _reservationRepository.GetById(id);
        }

        public void Delete(Reservation r)
        {
            _reservationRepository.Delete(r);
        }

        private string? GetReservationStatus(Reservation reservation)
        {
            if (reservation.EndDate < DateTime.Now && _reviewRepository.GetByReservationId(reservation.Id) == null)
                return (DateTime.Now - reservation.EndDate).TotalDays <= 5 ? "Past" : null;

            if (reservation.StartDate > DateTime.Now)
                return "Upcoming";

            if(reservation.EndDate > DateTime.Now)
                return "Ongoing";

            return null;
        }
    }
}
