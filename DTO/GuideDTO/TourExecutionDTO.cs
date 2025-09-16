using BookingApp.Model.GuideModel;
using BookingApp.DTO.TouristDTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.GuideDTO
{
    public class TourExecutionDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private int _tourId;
        private DateTime _startTime;
        private ObservableCollection<KeyPointDTO> _visitedKeyPoints;
        private ObservableCollection<TouristAttendanceDTO> _touristAttendances;
        private ObservableCollection<TouristInfoDTO> _tourists;
        private bool _isActive;
        private bool _isFinished;
        private TourDTO _tour;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public int TourId
        {
            get => _tourId;
            set { _tourId = value; OnPropertyChanged(); }
        }

        public DateTime StartTime
        {
            get => _startTime;
            set { _startTime = value; OnPropertyChanged(); }
        }

        public ObservableCollection<KeyPointDTO> VisitedKeyPoints
        {
            get => _visitedKeyPoints;
            set { _visitedKeyPoints = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TouristAttendanceDTO> TouristAttendances
        {
            get => _touristAttendances;
            set { _touristAttendances = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TouristInfoDTO> Tourists
        {
            get => _tourists;
            set { _tourists = value; OnPropertyChanged(); }
        }

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(); }
        }

        public bool IsFinished
        {
            get => _isFinished;
            set { _isFinished = value; OnPropertyChanged(); }
        }

        public TourDTO Tour
        {
            get => _tour;
            set { _tour = value; OnPropertyChanged(); }
        }

        public TourExecutionDTO() { }

        public TourExecutionDTO(TourExecution execution)
        {
            Id = execution.Id;
            TourId = execution.TourId;
            StartTime = execution.StartTime;
            VisitedKeyPoints = new ObservableCollection<KeyPointDTO>(
                execution.VisitedKeyPoints.Select(kp => new KeyPointDTO(kp))
            );
            TouristAttendances = new ObservableCollection<TouristAttendanceDTO>(
                execution.TouristAttendances.Select(ta => new TouristAttendanceDTO(ta))
            );
            Tourists = new ObservableCollection<TouristInfoDTO>(
                execution.Tourists.Select(t => new TouristInfoDTO(t))
            );
            IsActive = execution.IsActive;
            IsFinished = execution.IsFinished;
            Tour = new TourDTO(execution.Tour);
        }

        public TourExecution ToModel()
        {
            var model = new TourExecution
            {
                Id = this.Id,
                TourId = this.TourId,
                StartTime = this.StartTime,
                VisitedKeyPoints = this.VisitedKeyPoints.Select(kpDto => kpDto.ToModel()).ToList(),
                TouristAttendances = this.TouristAttendances.Select(taDto => taDto.ToModel()).ToList(),
                Tourists = this.Tourists.Select(tDto => tDto.ToModel()).ToList(),
                IsActive = this.IsActive,
                IsFinished = this.IsFinished,
                Tour = this.Tour.ToModel()
            };
            return model;
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
