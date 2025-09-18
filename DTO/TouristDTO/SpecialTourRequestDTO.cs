using BookingApp.DTO.TouristDTO;
using BookingApp.Model;
using BookingApp.Model.TouristModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.TouristDTO
{
    public class SpecialTourRequestDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private Location _destination;
        private string _description;
        private CultureInfo _language;
        private ObservableCollection<TouristInfoDTO> _tourists;
        private int _numberOfGuests;
        private DateTime _earliestDate;
        private DateTime _latestDate;
        private RequestStatus _status;
        private DateTime _tourDate;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public Location Destination
        {
            get => _destination;
            set { _destination = value; OnPropertyChanged(); }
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

        public ObservableCollection<TouristInfoDTO> Tourists
        {
            get => _tourists;
            set { _tourists = value; OnPropertyChanged(); }
        }

        public int NumberOfGuests
        {
            get => _numberOfGuests;
            set { _numberOfGuests = value; OnPropertyChanged(); }
        }

        public DateTime EarliestDate
        {
            get => _earliestDate;
            set { _earliestDate = value; OnPropertyChanged(); }
        }

        public DateTime LatestDate
        {
            get => _latestDate;
            set { _latestDate = value; OnPropertyChanged(); }
        }

        public RequestStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public DateTime TourDate
        {
            get => _tourDate;
            set { _tourDate = value; OnPropertyChanged(); }
        }

        public SpecialTourRequestDTO() { }

        public SpecialTourRequestDTO(SpecialTourRequest request)
        {
            Id = request.Id;
            Destination = request.Destination;
            Description = request.Description;
            Language = request.Language;
            Tourists = new ObservableCollection<TouristInfoDTO>(
                request.Tourists.Select(t => new TouristInfoDTO(t))
            );
            NumberOfGuests = request.NumberOfGuests;
            EarliestDate = request.EarliestDate;
            LatestDate = request.LatestDate;
            Status = request.Status;
            TourDate = request.TourDate;
        }

        public SpecialTourRequest ToModel()
        {
            return new SpecialTourRequest(
                Destination,
                Description,
                Language,
                new List<TouristInfo>(Tourists.Select(t => t.ToModel())),
                EarliestDate,
                LatestDate
            )
            {
                Id = this.Id,
                NumberOfGuests = this.NumberOfGuests,
                Status = this.Status,
                TourDate = this.TourDate
            };
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
