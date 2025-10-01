using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.DTO.OwnerDTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.GuideDTO
{
    public class TourDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private string _name;
        private LocationDTO _location;
        private string _description;
        private CultureInfo _language;
        private int _capacity;
        private ObservableCollection<KeyPointDTO> _keyPoints;
        private ObservableCollection<DateTime> _startTimes;
        private TimeSpan _duration;
        private ObservableCollection<string> _imagePaths;
        private int _guideId;
        private DateTime? _nextActiveStartTime;
        private DateTime? _minStartDate;
        private DateTime? _maxStartDate;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public LocationDTO Location
        {
            get => _location;
            set { _location = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public CultureInfo Language
        {
            get => _language;
            set { _language = value; OnPropertyChanged(); }
        }

        public int Capacity
        {
            get => _capacity;
            set { _capacity = value; OnPropertyChanged(); }
        }

        public ObservableCollection<KeyPointDTO> KeyPoints
        {
            get => _keyPoints;
            set { _keyPoints = value; OnPropertyChanged(); }
        }

        public ObservableCollection<DateTime> StartTimes
        {
            get => _startTimes;
            set { _startTimes = value; OnPropertyChanged(); }
        }

        public TimeSpan Duration
        {
            get => _duration;
            set
            {
                _duration = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DurationHours));
                OnPropertyChanged(nameof(DurationMinutes));
            }
        }

        public int DurationHours
        {
            get => _duration.Hours;
            set
            {
                Duration = new TimeSpan(value, DurationMinutes, 0);
            }
        }

        public int DurationMinutes
        {
            get => _duration.Minutes;
            set
            {
                Duration = new TimeSpan(DurationHours, value, 0);
            }
        }

        public ObservableCollection<string> ImagePaths
        {
            get => _imagePaths;
            set { _imagePaths = value; OnPropertyChanged(); }
        }

        public int GuideId
        {
            get => _guideId;
            set { _guideId = value; OnPropertyChanged(); }
        }

        public DateTime? NextActiveStartTime
        {
            get => _nextActiveStartTime;
            set { _nextActiveStartTime = value; OnPropertyChanged(); }
        }
        public DateTime? MinStartDate
        {
            get => _minStartDate;
            set { _minStartDate = value; OnPropertyChanged(); }
        }
        public DateTime? MaxStartDate
        {
            get => _maxStartDate;
            set { _maxStartDate = value; OnPropertyChanged(); }
        }

        public TourDTO() { }

        public TourDTO(Tour tour)
        {
            Id = tour.Id;
            Name = tour.Name;
            Location = LocationDTO.FromModel(tour.Location);
            Description = tour.Description;
            Language = tour.Language;
            Capacity = tour.Capacity;
            KeyPoints = new ObservableCollection<KeyPointDTO>(tour.KeyPoints.Select(kp => new KeyPointDTO(kp)));
            StartTimes = new ObservableCollection<DateTime>(tour.StartTimes);
            Duration = tour.Duration;
            ImagePaths = new ObservableCollection<string>(tour.ImagePaths);
            GuideId = tour.GuideId;
            NextActiveStartTime = tour.NextActiveStartTime;
        }

        public Tour ToModel()
        {
            return new Tour(
                Name,
                Location.ToModel(),
                Description,
                Language,
                Capacity,
                new List<KeyPoint>(KeyPoints.Select(kpDto => kpDto.ToModel())),
                new List<DateTime>(StartTimes),
                Duration,
                new List<string>(ImagePaths),
                GuideId
            )
            {
                Id = this.Id,
                NextActiveStartTime = this.NextActiveStartTime
            };
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
