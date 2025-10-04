using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.TouristModel;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.TouristDTO
{
    public class TourRequestDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private DateTime _createdAt;
        private LocationDTO _location;
        private string _description;
        private CultureInfo _language;
        private int _capacity;
        private DateTime? _startDateRange;
        private DateTime? _endDateRange;
        private TourRequestStatus _status;
        private ObservableCollection<TouristInfoDTO> _tourists;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }
        public DateTime CreatedAt
        {
            get => _createdAt;
            set { _createdAt = value; OnPropertyChanged(); }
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

        public DateTime? StartDateRange
        {
            get => _startDateRange;
            set { _startDateRange = value; OnPropertyChanged(); OnPropertyChanged(nameof(DateRangeDisplay)); }
        }

        public DateTime? EndDateRange
        {
            get => _endDateRange;
            set { _endDateRange = value; OnPropertyChanged(); OnPropertyChanged(nameof(DateRangeDisplay)); }
        }

        public TourRequestStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TouristInfoDTO> Tourists
        {
            get => _tourists;
            set { _tourists = value; OnPropertyChanged(); }
        }

        public TourRequestDTO()
        {
            Status = TourRequestStatus.Pending;
            Tourists = new ObservableCollection<TouristInfoDTO>();
        }

        public TourRequestDTO(int id, LocationDTO location, string description, CultureInfo language,
                              int capacity, DateTime? startDateRange, DateTime? endDateRange,
                              TourRequestStatus status, ObservableCollection<TouristInfoDTO> tourists)
        {
            Id = id;
            CreatedAt = DateTime.Now;
            Location = location;
            Description = description;
            Language = language;
            Capacity = capacity;
            StartDateRange = startDateRange;
            EndDateRange = endDateRange;
            Status = status;
            Tourists = tourists ?? new ObservableCollection<TouristInfoDTO>();
        }

        public string DateRangeDisplay =>
            $"{StartDateRange?.ToString("dd.MM.yyyy") ?? "?"} - {EndDateRange?.ToString("dd.MM.yyyy") ?? "?"}";

        public static TourRequestDTO FromModel(TourRequest model)
        {
            return new TourRequestDTO
            {
                Id = model.Id,
                CreatedAt = model.CreatedAt,
                Location = LocationDTO.FromModel(model.Location),
                Description = model.Description,
                Language = model.Language,
                Capacity = model.Capacity,
                StartDateRange = model.StartDateRange,
                EndDateRange = model.EndDateRange,
                Status = (TourRequestStatus)model.Status,
                Tourists = new ObservableCollection<TouristInfoDTO>(
                    model.Tourists.Select(t => new TouristInfoDTO(t)))
            };
        }

        public TourRequest ToModel()
        {
            return new TourRequest
            {
                Id = this.Id,
                CreatedAt = this.CreatedAt,
                Location = this.Location.ToModel(),
                Description = this.Description,
                Language = this.Language,
                Capacity = this.Capacity,
                StartDateRange = this.StartDateRange ?? DateTime.MinValue,
                EndDateRange = this.EndDateRange ?? DateTime.MinValue,
                Status = (Model.TouristModel.TourRequestStatus)this.Status,
                Tourists = this.Tourists.Select(t => t.ToModel()).ToList()
            };
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
