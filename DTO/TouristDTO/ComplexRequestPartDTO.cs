using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.TouristModel;

namespace BookingApp.DTO.TouristDTO
{
    public class ComplexRequestPartDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private LocationDTO _location;
        private string _description;
        private CultureInfo _language;
        private int _capacity;
        private DateTime? _startDateRange;
        private DateTime? _endDateRange;
        private TourRequestStatus _status;
        private TimeSpan? _duration;
        private DateTime? _startTime;
        private int? _guideId;

        public int Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged();
            }
        }
        public LocationDTO Location
        {
            get => _location;
            set
            {
                _location = value;
                OnPropertyChanged();
            }
        }
        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }
        public CultureInfo Language
        {
            get => _language;
            set
            {
                _language = value;
                OnPropertyChanged();
            }
        }
        public int Capacity
        {
            get => _capacity;
            set
            {
                _capacity = value;
                OnPropertyChanged();
            }
        }
        public DateTime? StartDateRange
        {
            get => _startDateRange;
            set
            {
                _startDateRange = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DateRangeDisplay));
            }
        }
        public DateTime? EndDateRange
        {
            get => _endDateRange;
            set
            {
                _endDateRange = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DateRangeDisplay));
            }
        }
        public TourRequestStatus Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
            }
        }
        public TimeSpan? Duration
        {
            get => _duration;
            set
            {
                _duration = value;
                OnPropertyChanged();
            }
        }
        public DateTime? StartTime
        {
            get => _startTime;
            set
            {
                _startTime = value;
                OnPropertyChanged();
            }
        }
        public int? GuideId
        {
            get => _guideId;
            set
            {
                _guideId = value;
                OnPropertyChanged();
            }
        }

        public ComplexRequestPartDTO()
        {
            Status = TourRequestStatus.Pending;
        }

        public ComplexRequestPartDTO(
            int id,
            LocationDTO location,
            string description,
            CultureInfo language,
            int capacity,
            DateTime? startDateRange,
            DateTime? endDateRange,
            TourRequestStatus status
        )
        {
            Id = id;
            Location = location;
            Description = description;
            Language = language;
            Capacity = capacity;
            StartDateRange = startDateRange;
            EndDateRange = endDateRange;
            Status = status;
        }

        public string DateRangeDisplay =>
            $"{StartDateRange?.ToString("dd.MM.yyyy") ?? "?"} - {EndDateRange?.ToString("dd.MM.yyyy") ?? "?"}";

        public static ComplexRequestPartDTO FromModel(ComplexRequestPart model)
        {
            return new ComplexRequestPartDTO
            {
                Id = model.Id,
                Location = LocationDTO.FromModel(model.Location),
                Description = model.Description,
                Language = model.Language,
                Capacity = model.Capacity,
                StartDateRange = model.StartDateRange,
                EndDateRange = model.EndDateRange,
                Status = (TourRequestStatus)model.Status,
                Duration = model.Duration,
                StartTime = model.StartTime,
                GuideId = model.GuideId
            };
        }

        public ComplexRequestPart ToModel()
        {
            return new ComplexRequestPart
            {
                Id = this.Id,
                Location = this.Location.ToModel(),
                Description = this.Description,
                Language = this.Language,
                Capacity = this.Capacity,
                StartDateRange = this.StartDateRange ?? DateTime.MinValue,
                EndDateRange = this.EndDateRange ?? DateTime.MinValue,
                Status = (Model.TouristModel.TourRequestStatus)this.Status,
                Duration = this.Duration,
                StartTime = this.StartTime,
                GuideId = this.GuideId
            };
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
