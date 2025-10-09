using BookingApp.DTO.GuestDTO;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Service.OwnerService;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service.GuestService
{
    internal class DisplayReservationService
    {
        private readonly IReservationRepository _reservationRepository = ReservationRepository.GetInstance();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly OwnerReviewRepository _reviewRepository = new OwnerReviewRepository();
        public Reservation GetById(int id)
        {
            return _reservationRepository.GetById(id);
        }
        public void Update(Reservation reservation)
        {
            _reservationRepository.Update(reservation);
        }
        public List<Reservation> GetReservationsByGuestId(int guestId)
        {
            return _reservationRepository.GetAll().Where(r => r.GuestId == guestId).ToList();
        }

        public Dictionary<string, List<AccommodationReservationDTO>>
        CategorizeReservationsByStatus(IEnumerable<Reservation> reservations, Dictionary<int, Accommodation> accommodations)
        {
            var categorized = InitializeCategories();
            var restrictionService = new RestrictionService();

            foreach (var reservation in reservations.Where(IsReservable))
            {
                    if (!accommodations.TryGetValue(reservation.AccommodationId, out var accommodation))
                        continue;

                    _accommodationService.LoadImages(accommodation);

                    var dto = CreateReservationDto(reservation, accommodation, restrictionService);

                    var status = GetReservationStatus(reservation);
                    if (status != null)
                    {
                        dto.Status = status;
                        categorized[status].Add(dto);
                    }
                
            }

            return categorized;
        }
        private bool IsReservable(Reservation reservation)
        {
            return !reservation.IsCancel;
        }

        private static Dictionary<string, List<AccommodationReservationDTO>> InitializeCategories()
        {
            return new Dictionary<string, List<AccommodationReservationDTO>>
            {
                { "Past", new List<AccommodationReservationDTO>() },
                { "Upcoming", new List<AccommodationReservationDTO>() },
                { "Ongoing", new List<AccommodationReservationDTO>() }
            };
        }

        private AccommodationReservationDTO CreateReservationDto(Reservation reservation, Accommodation accommodation, RestrictionService restrictionService)
        {
            var dto = AccommodationReservationDTO.From(reservation, accommodation);

            int cancelDays = (int)restrictionService.CanCancel(restrictionService.GetRestrictionForAccommodation(reservation.AccommodationId), reservation.StartDate);

            dto.CanCancel = cancelDays > 0;
            dto.CancelMessage = cancelDays > 0
                ? (cancelDays > 1
                    ? $"Can cancel for {cancelDays} more days"
                    : "Last day to cancel")
                : null;

            return dto;
        }

        private bool IsPast(Reservation reservation)
            => _reviewRepository.GetByReservationId(reservation.Id) == null &&
            (DateTime.Now - reservation.EndDate).TotalDays <= 5;

        private string? GetReservationStatus(Reservation reservation)
        {
            if (IsUpcoming(reservation)) return "Upcoming";
            if (IsOngoing(reservation)) return "Ongoing";
            if (IsPast(reservation)) return "Past";
            return null;
        }

        private bool IsUpcoming(Reservation reservation) => reservation.StartDate > DateTime.Now; 
        private bool IsOngoing(Reservation reservation) => reservation.EndDate > DateTime.Now;
    }

}
