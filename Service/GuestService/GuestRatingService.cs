using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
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
        public bool IsPendingReview(Reservation reservation)
        {
            return reservation.EndDate.AddDays(5) >= DateTime.Now;
        }
        public List<GuestRating> GetByGuestId(int guestId)
        {
            return _guestRatingRepo.GetAll().Where(gr => gr.GuestID == guestId).ToList();
        }

        public ObservableCollection<ReservationDTO> GetPendingReservationsForOwner(int ownerId)
        {
            var pendingReservations = _reservationRepo.GetPendingReviewsByOwner(ownerId);

            RemoveExpiredReservations(pendingReservations);

            var filteredReservations = pendingReservations
                .Where(r => r.RemainingDays > 0 && !r.IsReviewedByOwner)
                .OrderBy(r => r.RemainingDays)
                .ToList();

            return new ObservableCollection<ReservationDTO>(filteredReservations.Select(MapToDTO));
        }

        private void RemoveExpiredReservations(List<Reservation> reservations)
        {
            var expired = reservations.Where(r => r.RemainingDays <= 0).ToList();
            foreach (var r in expired)
                _reservationRepo.Delete(r);
        }
        private ReservationDTO MapToDTO(Reservation r)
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
        }
        public bool ValidateRating(int cleanliness, int ruleRespect)
        {
            return cleanliness >= 1 && cleanliness <= 5 && ruleRespect >= 1 && ruleRespect <= 5;
        }
        public bool SaveOrUpdateRating(User rater, ReservationDTO reservationDto)
        {
            string comment = CleanComment(reservationDto.Comment);

            var rating = GetOrCreateRating(rater.Id, reservationDto);
            rating.Cleanliness = reservationDto.Cleanliness;
            rating.RuleRespect = reservationDto.RuleRespect;
            rating.Comment = comment;
            rating.RatingDate = DateTime.Now;
            rating.DeadlineDate = reservationDto.EndDate.AddDays(5);

            SaveOrUpdateRatingInRepo(rating);

            MarkReservationReviewed(reservationDto.Id);

            return true;
        }
        private string CleanComment(string comment)
        {
            comment = comment?.Trim() ?? "";
            return comment == "Komentar" ? "" : comment;
        }
        public bool IsPendingReview(Reservation reservation, int guestId)
        {
            return reservation.EndDate.AddDays(5) >= DateTime.Now;
        }
        private GuestRating GetOrCreateRating(int raterId, ReservationDTO dto)
        {
            return _guestRatingRepo.GetAll()
                .FirstOrDefault(r => r.StayId == dto.Id && r.RaterID == raterId)
                ?? new GuestRating
                {
                    RaterID = raterId,
                    GuestID = _userRepo.GetByUsername(dto.GuestName)?.Id ?? 0,
                    AccommodationId = _accommodationRepo.GetIdByName(dto.AccommodationName),
                    StayId = dto.Id
                };
        }
        private void SaveOrUpdateRatingInRepo(GuestRating rating)
        {
            if (rating.Id == 0)
                _guestRatingRepo.Save(rating);
            else
                _guestRatingRepo.Update(rating);
        }
        private void MarkReservationReviewed(int reservationId)
        {
            var reservation = _reservationRepo.GetById(reservationId);
            if (reservation != null)
            {
                reservation.IsReviewedByOwner = true;
                _reservationRepo.Update(reservation);
            }
        }
        public GuestReviewDTO? GetCompletedReview(Reservation reservation, Accommodation accommodation, int guestId)
        {
            var guestReview = GetByGuestId(guestId)
                .FirstOrDefault(gr => gr.StayId == reservation.Id);

            return guestReview != null ? GuestReviewDTO.From(reservation, accommodation, guestReview) : null;
        }
    }
}
