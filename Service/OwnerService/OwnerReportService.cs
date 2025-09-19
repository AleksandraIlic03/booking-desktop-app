using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service.OwnerService
{
    public class OwnerReportService
    {
        private readonly AccommodationRepository _accRepo;
        private readonly OwnerReviewRepository _reviewsRepo;
        private readonly ReservationRepository _reservationsRepo;

        public OwnerReportService(
            AccommodationRepository accRepo,
            OwnerReviewRepository reviewsRepo,
            ReservationRepository reservationsRepo)
        {
            _accRepo = accRepo;
            _reviewsRepo = reviewsRepo;
            _reservationsRepo = reservationsRepo;
        }

        public List<AccommodationAverageRatingReportItemDTO> GetAverageRatingsForOwner(int ownerId)
        {
            var accommodations = _accRepo.GetByOwnerId(ownerId);
            var reviews = _reviewsRepo.GetAll();
            var reservations = _reservationsRepo.GetAll();

            var reportItems = new List<AccommodationAverageRatingReportItemDTO>();

            foreach (var acc in accommodations)
            {
                var accReviews = (from r in reviews
                                  join res in reservations on r.ReservationId equals res.Id
                                  where res.AccommodationId == acc.Id
                                  select r).ToList();

                if (accReviews.Any())
                {
                    reportItems.Add(new AccommodationAverageRatingReportItemDTO
                    {
                        AccommodationName = acc.Name,
                        Location = acc.Location != null ? $"{acc.Location.City}, {acc.Location.Country}" : "",
                        Type = acc.Type?.Name ?? "",
                        AvgCleanliness = accReviews.Average(x => x.Cleanliness),
                        AvgOwnerBehavior = accReviews.Average(x => x.OwnerBehavior),
                        RatingsCount = accReviews.Count
                    });
                }
            }

            return reportItems;
        }
    }
}
