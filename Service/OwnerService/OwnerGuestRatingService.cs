using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Model.OwnerModel;
using BookingApp.ViewModels.OwnerViewModels;

namespace BookingApp.Service.OwnerService
{
    public class OwnerGuestRatingService
    {
        private readonly ReservationRepository _reservationRepo;
        private readonly GuestRatingRepository _guestRatingRepo;
        private readonly AccommodationRepository _accommodationRepo;
        private readonly UserRepository _userRepo;
        private readonly OwnerReviewRepository _ownerReviewRepo;
        public OwnerGuestRatingService(  ReservationRepository reservationRepo,  GuestRatingRepository guestRatingRepo,   AccommodationRepository accommodationRepo,    UserRepository userRepo,  OwnerReviewRepository ownerReviewRepo)
        {
            _reservationRepo = reservationRepo;
            _guestRatingRepo = guestRatingRepo;
            _accommodationRepo = accommodationRepo;
            _userRepo = userRepo;
            _ownerReviewRepo = ownerReviewRepo;
        }
        public List<ReservationDTO> GetPendingReservations(User owner)
        {
            RemoveExpiredReservations(owner.Id);
            var pending = _reservationRepo.GetPendingReviewsByOwner(owner.Id)
                .Where(r => r.RemainingDays > 0 && !r.IsReviewedByOwner)
                .OrderBy(r => r.RemainingDays)
                .Select(MapToDTO)
                .ToList();
            return pending;
        }
        private void RemoveExpiredReservations(int ownerId)
        {
            var expired = _reservationRepo.GetPendingReviewsByOwner(ownerId)
                            .Where(r => r.RemainingDays <= 0)
                            .ToList();
            foreach (var r in expired)
                _reservationRepo.Delete(r);
        }
        public List<OwnerReviewViewModel> GetReviewedReservations(User owner)
        {
            var reviews = _ownerReviewRepo.GetAll()
                .Where(r => r.OwnerId == owner.Id) 
                .ToList();
            return reviews.Select(OwnerReviewViewModel.FromOwnerReview).ToList();
        }
        public OwnerReviewViewModel SaveGuestRating(User owner, ReservationDTO dto)
        {
            ValidateAndNormalize(dto);
            var rating = GetOrCreateRating(owner, dto);
            if (rating.Id == 0)
                _guestRatingRepo.Save(rating);
            else
                _guestRatingRepo.Update(rating);
            return MarkReservationReviewedAndGetReview(owner.Id, dto.Id);
        }
        private void ValidateAndNormalize(ReservationDTO dto)
        {
            if (dto.Cleanliness < 1 || dto.Cleanliness > 5 || dto.RuleRespect < 1 || dto.RuleRespect > 5)
                throw new Exception("Ocene moraju biti u rasponu 1-5.");
            dto.Comment = string.IsNullOrWhiteSpace(dto.Comment) || dto.Comment == "Komentar" ? "": dto.Comment.Trim();
        }
        private GuestRating GetOrCreateRating(User owner, ReservationDTO dto)
        {
            var rating = _guestRatingRepo.GetAll().FirstOrDefault(gr => gr.StayId == dto.Id && gr.RaterID == owner.Id)
                ?? new GuestRating
                {
                    RaterID = owner.Id,
                    GuestID = dto.GuestId,
                    AccommodationId = _accommodationRepo.GetIdByName(dto.AccommodationName),
                    StayId = dto.Id
                };
            rating.Cleanliness = dto.Cleanliness;
            rating.RuleRespect = dto.RuleRespect;
            rating.Comment = dto.Comment;
            rating.RatingDate = DateTime.Now;
            rating.DeadlineDate = dto.EndDate.AddDays(5);
            return rating;
        }
        private OwnerReviewViewModel MarkReservationReviewedAndGetReview(int ownerId, int reservationId)
        {
            var reservation = _reservationRepo.GetById(reservationId);
            if (reservation != null)
            {
                reservation.IsReviewedByOwner = true;
                _reservationRepo.Update(reservation);
            }
            var review = _ownerReviewRepo.GetAll() .FirstOrDefault(r => r.ReservationId == reservationId && r.OwnerId == ownerId);
            return OwnerReviewViewModel.FromOwnerReview(review);
        }
        private ReservationDTO MapToDTO(Reservation r)
        {
            var guest = _userRepo.GetById(r.GuestId);
            return new ReservationDTO
            {
                Id = r.Id,
                GuestId = guest?.Id ?? 0,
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
        }
    }
}
