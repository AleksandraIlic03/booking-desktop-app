using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace BookingApp.ViewModels.OwnerViewModels
{
    public class GuestRatingViewModel : INotifyPropertyChanged
    {
        private readonly User _user;
        private readonly ReservationRepository _reservationRepo = new ReservationRepository();
        private readonly GuestRatingRepository _guestRatingRepo = new GuestRatingRepository();
        private readonly AccommodationRepository _accommodationRepo = new AccommodationRepository();
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly OwnerReviewRepository _ownerReviewRepo = new OwnerReviewRepository();

        public ObservableCollection<ReservationDTO> PendingReservations { get; set; } = new();
        public ObservableCollection<OwnerReviewViewModel> OwnerReviews { get; set; } = new();

        public GuestRatingViewModel(User user)
        {
            _user = user;
            LoadPendingReservations();
            LoadAllReviewedOwnerReviews();
        }

        private void LoadPendingReservations()
        {
            var pending = _reservationRepo.GetPendingReviewsByOwner(_user.Id);

            
            var expired = pending.Where(r => r.RemainingDays <= 0).ToList();
            foreach (var r in expired)
                _reservationRepo.Delete(r);

            pending = _reservationRepo.GetPendingReviewsByOwner(_user.Id);

            var filtered = pending
                .Where(r => r.RemainingDays > 0 && !r.IsReviewedByOwner)
                .OrderBy(r => r.RemainingDays)
                .ToList();

            PendingReservations.Clear();
            foreach (var r in filtered)
            {
                var guest = _userRepo.GetById(r.GuestId);
                PendingReservations.Add(new ReservationDTO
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
                });
            }

            OnPropertyChanged(nameof(PendingReservations));
        }

        private void LoadAllReviewedOwnerReviews()
        {
            OwnerReviews.Clear();

            var stays = _guestRatingRepo.GetAll()
                .Where(gr => gr.RaterID == _user.Id)
                .Select(gr => gr.StayId)
                .Distinct()
                .ToList();

            if (!stays.Any()) return;

            var reviews = _ownerReviewRepo.GetAll()
                .Where(r => stays.Contains(r.ReservationId))
                .ToList();

            foreach (var r in reviews)
            {
                OwnerReviews.Add(OwnerReviewViewModel.FromOwnerReview(r));
            }

            OnPropertyChanged(nameof(OwnerReviews));
        }

        public void SaveRating(ReservationDTO dto)
        {
            if (!ValidateRating(dto.Cleanliness, dto.RuleRespect))
                throw new Exception("Ocene moraju biti u rasponu 1-5.");

            string comment = dto.Comment?.Trim() ?? "";
            if (comment == "Komentar") comment = "";

            var existing = _guestRatingRepo.GetAll()
                .FirstOrDefault(gr => gr.StayId == dto.Id && gr.RaterID == _user.Id);

            if (existing == null)
            {
                var rating = new GuestRating
                {
                    RaterID = _user.Id,
                    GuestID = dto.GuestId,
                    AccommodationId = _accommodationRepo.GetIdByName(dto.AccommodationName),
                    Cleanliness = dto.Cleanliness,
                    RuleRespect = dto.RuleRespect,
                    Comment = comment,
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
                existing.Comment = comment;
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

            PendingReservations.Remove(dto);
            LoadAllReviewedOwnerReviews();
        }

        private bool ValidateRating(int cleanliness, int ruleRespect) =>
            cleanliness >= 1 && cleanliness <= 5 && ruleRespect >= 1 && ruleRespect <= 5;

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
