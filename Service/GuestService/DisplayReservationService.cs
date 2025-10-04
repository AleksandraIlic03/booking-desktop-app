using BookingApp.DTO.GuestDTO;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Service.OwnerService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.GuestService
{
    internal class DisplayReservationService
    {
        private readonly IReservationRepository _reservationRepository = new ReservationRepository();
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

            foreach (var reservation in reservations)
            {
                if (!reservation.IsCancel)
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
            }

            return categorized;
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

            var restriction = restrictionService.GetRestrictionForAccommodation(reservation.AccommodationId);
            var cancelDays = restrictionService.CanCancel(restriction, reservation.StartDate);
            if(cancelDays > 0)
            {
                dto.CanCancel = true;
                dto.CancelMessage = cancelDays > 1
                    ? $"Can cancel for {cancelDays} more days"
                    : cancelDays == 1
                        ? "Can cancel for 1 more day"
                        : "Last day to cancel";
            }
            else
            {
                dto.CanCancel = false;
            }
            return dto;
        }

        private string? GetReservationStatus(Reservation reservation)
        {
            if (reservation.EndDate < DateTime.Now && _reviewRepository.GetByReservationId(reservation.Id) == null)
                return (DateTime.Now - reservation.EndDate).TotalDays <= 5 ? "Past" : null;

            if (reservation.StartDate > DateTime.Now)
                return "Upcoming";

            if (reservation.EndDate > DateTime.Now)
                return "Ongoing";

            return null;
        }
    }
}
