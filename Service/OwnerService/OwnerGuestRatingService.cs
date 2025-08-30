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
            var stays = _guestRatingRepo.GetAll()
                .Where(gr => gr.RaterID == owner.Id)
                .Select(gr => gr.StayId)
                .Distinct()
                .ToList();
            if (!stays.Any()) return new List<OwnerReviewViewModel>();
            var reviews = _ownerReviewRepo.GetAll()
                .Where(r => stays.Contains(r.ReservationId))
                .ToList();
            return reviews.Select(OwnerReviewViewModel.FromOwnerReview).ToList();
        }
        public void SaveGuestRating(User owner, ReservationDTO dto)
        {
            if (dto.Cleanliness < 1 || dto.Cleanliness > 5 ||
                dto.RuleRespect < 1 || dto.RuleRespect > 5)
                throw new Exception("Ocene moraju biti u rasponu 1-5.");
            dto.Comment = string.IsNullOrWhiteSpace(dto.Comment) || dto.Comment == "Komentar"
                            ? "" : dto.Comment.Trim();
            var existing = _guestRatingRepo.GetAll()
                .FirstOrDefault(gr => gr.StayId == dto.Id && gr.RaterID == owner.Id);
            if (existing == null)
            {
                var rating = new GuestRating
                {
                    RaterID = owner.Id,
                    GuestID = dto.GuestId,
                    AccommodationId = _accommodationRepo.GetIdByName(dto.AccommodationName),
                    Cleanliness = dto.Cleanliness,
                    RuleRespect = dto.RuleRespect,
                    Comment = dto.Comment,
                    RatingDate = DateTime.Now,
                    DeadlineDate = dto.EndDate.AddDays(5),
                    StayId = dto.Id
                };
                _guestRatingRepo.Save(rating);
            }
            else
            {
                existing.Cleanliness = dto.Cleanliness;
                existing.RuleRespect = dto.RuleRespect;
                existing.Comment = dto.Comment;
                existing.RatingDate = DateTime.Now;
                existing.DeadlineDate = dto.EndDate.AddDays(5);
                _guestRatingRepo.Update(existing);
            }
            var reservation = _reservationRepo.GetById(dto.Id);
            if (reservation != null)
            {
                reservation.IsReviewedByOwner = true;
                _reservationRepo.Update(reservation);
            }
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
