using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using BookingApp.ViewModels.TouristViewModel;

namespace BookingApp.Service.TouristService
{
    public class TouristService
    {
        private readonly TourReservationRepository _reservationRepo = new();
        private readonly TourRepository _tourRepo = new();
        private readonly TourExecutionRepository _executionRepo = new();
        private readonly TourReviewRepository _reviewRepo = new();

        /// <summary>
        /// Dohvata sve buduće rezervacije za prosleđenog korisnika
        /// </summary>
        public List<TourReservationDisplay> GetUpcomingReservations(User user)
        {
            var tours = _tourRepo.GetAll();
            var reservations = _reservationRepo.GetAll()
                .Where(r => r.ReservationDate.Date >= DateTime.Today.Date)
                .ToList();

            var displayList = reservations.Select(r =>
            {
                var execution = _executionRepo.GetAll()
                    .FirstOrDefault(te => te.TourId == r.TourId && te.StartTime.Date == r.ReservationDate.Date);

                return new TourReservationDisplay
                {
                    ExecutionId = execution?.Id ?? 0,
                    Name = tours.FirstOrDefault(t => t.Id == r.TourId)?.Name ?? "Unknown Tour",
                    Location = tours.FirstOrDefault(t => t.Id == r.TourId)?.Location.ToString() ?? "Unknown Location",
                    Length = tours.FirstOrDefault(t => t.Id == r.TourId)?.Duration ?? TimeSpan.Zero,
                    Date = r.ReservationDate.Date,
                    Time = r.ReservationDate.TimeOfDay.ToString(@"hh\:mm"),
                };
            }).ToList();

            return displayList;
        }

        /// <summary>
        /// Dohvata sve prošle ture koje je korisnik mogao da ocenjuje
        /// </summary>
        public List<TourRatingDisplay> GetPastTours(User user)
        {
            var pastExecutions = _executionRepo.GetAll()
                .Where(te => te.IsFinished) // TODO: filtrirati da li je baš ovaj turist prisustvovao
                .ToList();

            var result = pastExecutions.Select(exec =>
            {
                var reviews = _reviewRepo.GetByExecutionId(exec.Id);
                double rating = reviews.Any()
                    ? Math.Round((reviews[0].TourInterestingness +
                                  reviews[0].GuideLanguage +
                                  reviews[0].GuideKnowledge) / 3.0, 2)
                    : 0.0;

                return new TourRatingDisplay
                {
                    ExecutionId = exec.Id,
                    Name = exec.Tour?.Name ?? "Unknown Tour",
                    Location = exec.Tour?.Location?.ToString() ?? "Unknown Location",
                    StartTime = exec.StartTime,
                    Rating = rating
                };
            }).ToList();

            return result;
        }

        /// <summary>
        /// Vraća jednu egzekuciju ture po ID-u
        /// </summary>
        public TourExecution GetExecutionById(int id)
        {
            return _executionRepo.GetById(id);
        }

    }
}
