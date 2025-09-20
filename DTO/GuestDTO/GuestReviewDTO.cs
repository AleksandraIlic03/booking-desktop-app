using BookingApp.Model.OwnerModel;
using BookingApp.Model.GuestModel;
using System;
using System.ComponentModel;

namespace BookingApp.DTO.GuestDTO
{
    public class GuestReviewDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private AccommodationDTOGuest _accommodation;
        public AccommodationDTOGuest Accommodation
        {
            get => _accommodation;
            set
            {
                _accommodation = value;
                OnPropertyChanged(nameof(Accommodation));
            }
        }
        public Reservation Reservation { get; set; }
        public string Comment { get; set; }
        public int Cleanliness { get; set; }
        public int RuleRespect { get; set; }
        public double OverallRating => (double)((Cleanliness + RuleRespect) / 2.0);
        public string Status => string.IsNullOrEmpty(Comment) ? "Pending" : "Completed";
        public static GuestReviewDTO From(Reservation reservation, Accommodation accommodation, GuestRating rating = null)
        {
            return new GuestReviewDTO
            {
                Id = rating?.Id ?? 0,
                Reservation = reservation,
                Accommodation = AccommodationDTOGuest.FromModel(accommodation),
                Cleanliness = rating != null ? (int)rating.Cleanliness : 0,
                RuleRespect = rating != null ? (int)rating.RuleRespect : 0,
                Comment = rating?.Comment ?? string.Empty
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
