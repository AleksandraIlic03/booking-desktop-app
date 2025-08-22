using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media.Imaging;
using BookingApp.Repository;
using BookingApp.Serializer;
using System.IO;
using BookingApp.Repository.OwnerRepository;
using System.Collections.ObjectModel;

namespace BookingApp.Model.OwnerModel
{
    public class Accommodation : ISerializable, INotifyPropertyChanged
    {
        public ObservableCollection<string> VisibleImages { get; set; } = new ObservableCollection<string>();

        public int Id { get; set; }
        public string Name { get; set; }
        public Location Location { get; set; }
        public AccommodationType Type { get; set; }

        public int OwnerId { get; set; }  

        public int MaxGuests { get; set; }
        public int MinReservationDays { get; set; }
        public int CancellationDeadLineDays { get; set; }

        public List<Image> Images { get; set; } = new List<Image>();

        private bool _isFavorite;

        public bool IsFavorite
        {
            get => _isFavorite;
            set
            {
                _isFavorite = value;
                OnPropertyChanged(nameof(IsFavorite));
            }
        }

        private int _currentImageIndex;

        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                _currentImageIndex = value;
                OnPropertyChanged(nameof(CurrentImage));
                OnPropertyChanged(nameof(CurrentBitmapImage));
                UpdateVisibleImages(); // update tri slike
            }
        }

        public Image CurrentImage => Images != null && Images.Count > 0 && CurrentImageIndex < Images.Count
            ? Images[CurrentImageIndex]
            : null;

        public void UpdateVisibleImages()
        {
            VisibleImages.Clear();
            for (int i = CurrentImageIndex; i < CurrentImageIndex + 3 && i < Images.Count; i++)
            {
                VisibleImages.Add(Images[i].Path); // Path se koristi sa converterom
            }
        }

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
            OwnerId.ToString(),
            IsFavorite.ToString()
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

            if (values.Length > 9) // ako je oznaceno da je favorit
                IsFavorite = bool.Parse(values[9]);
            else
                IsFavorite = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public BitmapImage CurrentBitmapImage
        {
            get
            {
                if (CurrentImage == null || string.IsNullOrWhiteSpace(CurrentImage.Path))
                    return null;

                string relativePath = CurrentImage.Path.Replace("/", "\\");
                string baseDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
                string absolutePath = Path.Combine(baseDir, relativePath);

                if (!File.Exists(absolutePath))
                    return null;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(absolutePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                return bitmap;
            }
        }


    }
}
