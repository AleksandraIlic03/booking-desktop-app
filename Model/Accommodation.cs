using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using BookingApp.Repository;
using BookingApp.Serializer;

namespace BookingApp.Model
{
    public class Accommodation : ISerializable, INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Location Location { get; set; }
        public AccommodationType Type { get; set; }

        public int OwnerId { get; set; }  

        public int MaxGuests { get; set; }
        public int MinReservationDays { get; set; }
        public int CancellationDeadLineDays { get; set; }

        public List<Image> Images { get; set; } = new List<Image>();

        private int _currentImageIndex;

        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                _currentImageIndex = value;
                OnPropertyChanged(nameof(CurrentImage));
            }
        }

        public Image CurrentImage => Images != null && Images.Count > 0 && CurrentImageIndex < Images.Count
            ? Images[CurrentImageIndex]
            : null;

        public Accommodation() { }

        public Accommodation(string name, Location location, AccommodationType type, int ownerId,
                             int maxGuests, int minReservationDays, int cancellationDeadLineDays)
        {
            Name = name;
            Location = location;
            Type = type;
            OwnerId = ownerId;
            MaxGuests = maxGuests;
            MinReservationDays = minReservationDays;
            CancellationDeadLineDays = cancellationDeadLineDays;
            Images = new List<Image>();
        }

        public string[] ToCSV()
        {
            return new string[]
            {
            Id.ToString(),
            Name,
            Location?.City ?? "",
            Location?.Country ?? "",
            Type?.Name ?? "",
            MaxGuests.ToString(),
            MinReservationDays.ToString(),
            CancellationDeadLineDays.ToString(),
            OwnerId.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Name = values[1];

            var locationRepo = new LocationRepository();
            var typeRepo = new AccommodationTypeRepository();

            Location = locationRepo.GetByCityAndCountry(values[2], values[3]);
            Type = typeRepo.GetAll().FirstOrDefault(t => t.Name == values[4]);

            MaxGuests = Convert.ToInt32(values[5]);
            MinReservationDays = Convert.ToInt32(values[6]);
            CancellationDeadLineDays = Convert.ToInt32(values[7]);

            OwnerId = Convert.ToInt32(values[8]);

            Images = new List<Image>();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
