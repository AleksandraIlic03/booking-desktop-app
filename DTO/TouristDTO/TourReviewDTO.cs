using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.TouristDTO
{
    public class TourReviewDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private int _executionId;
        private TouristInfoDTO _tourist;
        private KeyPointDTO _joinedAt;
        private int _guideKnowledge;
        private int _guideLanguage;
        private int _tourInterestingness;
        private string _comment;
        private string _imagePath;
        private bool _isValid;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public int ExecutionId
        {
            get => _executionId;
            set { _executionId = value; OnPropertyChanged(); }
        }

        public TouristInfoDTO Tourist
        {
            get => _tourist;
            set { _tourist = value; OnPropertyChanged(); }
        }

        public KeyPointDTO JoinedAt
        {
            get => _joinedAt;
            set { _joinedAt = value; OnPropertyChanged(); }
        }

        public int GuideKnowledge
        {
            get => _guideKnowledge;
            set { _guideKnowledge = value; OnPropertyChanged(); }
        }

        public int GuideLanguage
        {
            get => _guideLanguage;
            set { _guideLanguage = value; OnPropertyChanged(); }
        }

        public int TourInterestingness
        {
            get => _tourInterestingness;
            set { _tourInterestingness = value; OnPropertyChanged(); }
        }

        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(); }
        }

        public string ImagePath
        {
            get => _imagePath;
            set { _imagePath = value; OnPropertyChanged(); }
        }

        public bool IsValid
        {
            get => _isValid;
            set { _isValid = value; OnPropertyChanged(); }
        }

        public TourReviewDTO() { }

        public TourReviewDTO(TourReview review)
        {
            Id = review.Id;
            ExecutionId = review.ExecutionId;
            Tourist = new TouristInfoDTO(review.Tourist);
            JoinedAt = new KeyPointDTO(review.JoinedAt);
            GuideKnowledge = review.GuideKnowledge;
            GuideLanguage = review.GuideLanguage;
            TourInterestingness = review.TourInterestingness;
            Comment = review.Comment;
            ImagePath = review.ImagePath;
            IsValid = review.IsValid;
        }

        public TourReview ToModel()
        {
            return new TourReview(
                ExecutionId,
                Tourist.ToModel(),
                JoinedAt.ToModel(),
                GuideKnowledge,
                GuideLanguage,
                TourInterestingness,
                Comment,
                ImagePath,
                IsValid
            )
            {
                Id = this.Id
            };
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
