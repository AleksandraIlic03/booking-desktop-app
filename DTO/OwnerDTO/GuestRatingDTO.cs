using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.OwnerDTO
{
    public class GuestRatingDTO
    {
        public int Id { get; set; }

        private int _raterID;
        public int RaterID
        {
            get => _raterID;
            set { _raterID = value; OnPropertyChanged(nameof(RaterID)); }
        }

        private int _guestID;
        public int GuestID
        {
            get => _guestID;
            set { _guestID = value; OnPropertyChanged(nameof(GuestID)); }
        }

        private int _accommodationId;
        public int AccommodationId
        {
            get => _accommodationId;
            set { _accommodationId = value; OnPropertyChanged(nameof(AccommodationId)); }
        }

        private int? _cleanliness;
        public int? Cleanliness
        {
            get => _cleanliness;
            set { _cleanliness = value; OnPropertyChanged(nameof(Cleanliness)); }
        }

        private int? _ruleRespect;
        public int? RuleRespect
        {
            get => _ruleRespect;
            set { _ruleRespect = value; OnPropertyChanged(nameof(RuleRespect)); }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(nameof(Comment)); }
        }

        private DateTime _ratingDate;
        public DateTime RatingDate
        {
            get => _ratingDate;
            set { _ratingDate = value; OnPropertyChanged(nameof(RatingDate)); }
        }

        private DateTime _deadlineDate;
        public DateTime DeadlineDate
        {
            get => _deadlineDate;
            set { _deadlineDate = value; OnPropertyChanged(nameof(DeadlineDate)); }
        }

        private int _stayId;
        public int StayId
        {
            get => _stayId;
            set { _stayId = value; OnPropertyChanged(nameof(StayId)); }
        }

        // Konverzija iz modela u DTO
        public static GuestRatingDTO FromModel(GuestRating rating)
        {
            return new GuestRatingDTO
            {
                Id = rating.Id,
                RaterID = rating.RaterID,
                GuestID = rating.GuestID,
                AccommodationId = rating.AccommodationId,
                Cleanliness = rating.Cleanliness,
                RuleRespect = rating.RuleRespect,
                Comment = rating.Comment,
                RatingDate = rating.RatingDate,
                DeadlineDate = rating.DeadlineDate,
                StayId = rating.StayId
            };
        }

        // Konverzija iz DTO u model
        public GuestRating ToModel()
        {
            return new GuestRating
            {
                Id = this.Id,
                RaterID = this.RaterID,
                GuestID = this.GuestID,
                AccommodationId = this.AccommodationId,
                Cleanliness = this.Cleanliness ?? 0,
                RuleRespect = this.RuleRespect ?? 0,
                Comment = this.Comment,
                RatingDate = this.RatingDate,
                DeadlineDate = this.DeadlineDate,
                StayId = this.StayId
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}