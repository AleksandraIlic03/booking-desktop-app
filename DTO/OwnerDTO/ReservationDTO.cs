using System;
using System.ComponentModel;

namespace BookingApp.Model
{
    public class ReservationDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public string GuestName { get; set; }
        public string AccommodationName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string RatingDeadlineInfo { get; set; }
        public bool IsReviewedByOwner { get; set; }
        public int AccommodationId { get; set; }
        public int NumberOfNights { get; set; }
        public int NumberOfGuests { get; set; }

        // Za ocene i komentar koje se unose u UI
        private int _cleanliness;
        public int Cleanliness
        {
            get => _cleanliness;
            set
            {
                if (_cleanliness != value)
                {
                    _cleanliness = value;
                    OnPropertyChanged(nameof(Cleanliness));
                }
            }
        }

        private int _ruleRespect;
        public int RuleRespect
        {
            get => _ruleRespect;
            set
            {
                if (_ruleRespect != value)
                {
                    _ruleRespect = value;
                    OnPropertyChanged(nameof(RuleRespect));
                }
            }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set
            {
                if (_comment != value)
                {
                    _comment = value;
                    OnPropertyChanged(nameof(Comment));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        public int CleanlinessIndex
        {
            get => Cleanliness > 0 ? Cleanliness - 1 : -1;
            set
            {
                int newValue = value + 1;
                if (Cleanliness != newValue)
                {
                    Cleanliness = newValue;
                    OnPropertyChanged(nameof(CleanlinessIndex));
                }
            }
        }

        public int RuleRespectIndex
        {
            get => RuleRespect > 0 ? RuleRespect - 1 : -1;
            set
            {
                int newValue = value + 1;
                if (RuleRespect != newValue)
                {
                    RuleRespect = newValue;
                    OnPropertyChanged(nameof(RuleRespectIndex));
                }
            }
        }

    }
}
