using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace BookingApp.Service.OwnerService
{
    public class GuestRatingService
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly GuestRatingRepository _guestRatingRepo;
        private readonly AccommodationRepository _accommodationRepo;
        private readonly UserRepository _userRepo;

        public GuestRatingService()
        {
            _reservationRepo = new ReservationRepository();
            _guestRatingRepo = new GuestRatingRepository();
            _accommodationRepo = new AccommodationRepository();
            _userRepo = new UserRepository();
        }

        public List<GuestRating> GetByGuestId(int guestId)
        {
            return _guestRatingRepo.GetAll().Where(gr => gr.GuestID == guestId).ToList();
        }

        public ObservableCollection<ReservationDTO> GetPendingReservationsForOwner(int ownerId)
        {
            var pendingReservations = _reservationRepo.GetPendingReviewsByOwner(ownerId);

            
            var expiredReservations = pendingReservations.Where(r => r.RemainingDays <= 0).ToList();
            foreach (var expired in expiredReservations)
            {
                _reservationRepo.Delete(expired);
            }

            pendingReservations = _reservationRepo.GetPendingReviewsByOwner(ownerId);

            var filteredReservations = pendingReservations
                .Where(r => r.RemainingDays > 0 && !r.IsReviewedByOwner)
                .OrderBy(r => r.RemainingDays)
                .ToList();

            var dtoList = filteredReservations.Select(r =>
            {
                var guest = _userRepo.GetById(r.GuestId);
                return new ReservationDTO
                {
                    Id = r.Id,
                    GuestName = guest?.Username ?? "Nepoznat gost",
                    AccommodationName = _accommodationRepo.GetAccommodationNameById(r.AccommodationId.ToString()),
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    IsReviewedByOwner = r.IsReviewedByOwner,
                    RatingDeadlineInfo = r.RatingDeadlineInfo,
                    Cleanliness = 0,
                    RuleRespect = 0,
                    Comment = ""
                };
            });

            return new ObservableCollection<ReservationDTO>(dtoList);
        }

        public bool ValidateRating(int cleanliness, int ruleRespect)
        {
            return cleanliness >= 1 && cleanliness <= 5 && ruleRespect >= 1 && ruleRespect <= 5;
        }

        public bool SaveOrUpdateRating(User rater, ReservationDTO reservationDto)
        {
            string comment = reservationDto.Comment?.Trim() ?? "";
            if (comment == "Komentar") comment = "";

            var existingRating = _guestRatingRepo.GetAll()
                .FirstOrDefault(r => r.StayId == reservationDto.Id && r.RaterID == rater.Id);

            if (existingRating == null)
            {
                var rating = new GuestRating
                {
                    RaterID = rater.Id,
                    GuestID = _userRepo.GetByUsername(reservationDto.GuestName)?.Id ?? 0,
                    AccommodationId = _accommodationRepo.GetIdByName(reservationDto.AccommodationName),
                    Cleanliness = reservationDto.Cleanliness,
                    RuleRespect = reservationDto.RuleRespect,
                    Comment = comment,
                    RatingDate = DateTime.Now,
                    DeadlineDate = reservationDto.EndDate.AddDays(5),
                    StayId = reservationDto.Id
                };

                var savedRating = _guestRatingRepo.Save(rating);
                if (savedRating.Id == 0)
                    return false;
            }
            else
            {
                existingRating.Cleanliness = reservationDto.Cleanliness;
                existingRating.RuleRespect = reservationDto.RuleRespect;
                existingRating.Comment = comment;
                existingRating.RatingDate = DateTime.Now;
                existingRating.DeadlineDate = reservationDto.EndDate.AddDays(5);

                _guestRatingRepo.Update(existingRating);
            }

            var reservation = _reservationRepo.GetById(reservationDto.Id);
            if (reservation != null)
            {
                reservation.IsReviewedByOwner = true;
                _reservationRepo.Update(reservation);
            }

            return true;
        }
    }
}
