using BookingApp.Model.OwnerModel;
using BookingApp.Model.GuestModel;
using System;
using System.ComponentModel;

namespace BookingApp.DTO.GuestDTO
{
    public class GuestReviewDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }


        private Accommodation _accommodation;
        public Accommodation Accommodation
        {
            get => _accommodation;
            set
            {
                _accommodation = value;
                OnPropertyChanged(nameof(Accommodation));
            }
        }

        public Reservation Reservation { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Comment { get; set; }
        public int Cleanliness { get; set; }
        public int RuleRespect { get; set; }

        public double OverallRating => (double)((Cleanliness + RuleRespect) / 2.0);


        public string Status => string.IsNullOrEmpty(Comment) ? "Pending" : "Completed";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
