using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace BookingApp.DTO.GuestDTO
{
    public class AccommodationDTOGuest : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public double Rating { get; set; }

        private LocationDTO _location = new LocationDTO();
        public LocationDTO Location
        {
            get => _location;
            set
            {
                if (_location != value)
                {
                    _location = value;
                    OnPropertyChanged(nameof(Location));
                }
            }
        }
        private bool _isFavorite;
        public bool IsFavorite
        {
            get => _isFavorite;
            set
            {
                if (_isFavorite != value)
                {
                    _isFavorite = value;
                    OnPropertyChanged(nameof(IsFavorite));
                }
            }
        }
        private AccommodationTypeDTO _type = new AccommodationTypeDTO();
        public AccommodationTypeDTO Type
        {
            get => _type;
            set
            {
                if (_type != value)
                {
                    _type = value;
                    OnPropertyChanged(nameof(Type));
                }
            }
        }
        public string[] ImagePaths { get; set; } = new string[0];
        public List<ImageDTO> Images { get; set; } = new List<ImageDTO>();

        private int _currentImageIndex;
        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                if (_currentImageIndex != value)
                {
                    _currentImageIndex = value;
                    OnPropertyChanged(nameof(CurrentImageIndex));
                    OnPropertyChanged(nameof(CurrentImage));
                    OnPropertyChanged(nameof(CurrentBitmapImage));
                    UpdateVisibleImages(); 
                }
            }
        }
        private int _maxGuests;
        public int MaxGuests
        {
            get => _maxGuests;
            set { _maxGuests = value; OnPropertyChanged(nameof(MaxGuests)); }
        }
        private int _minDays;
        public int MinDays
        {
            get => _minDays;
            set { _minDays = value; OnPropertyChanged(nameof(MinDays)); }
        }
        private int _cancelDeadline;
        public int CancelDeadline
        {
            get => _cancelDeadline;
            set { _cancelDeadline = value; OnPropertyChanged(nameof(CancelDeadline)); }
        }
        public ObservableCollection<string> VisibleImages { get; set; } = new ObservableCollection<string>();
        public ImageDTO CurrentImage => Images != null && Images.Count > 0 && CurrentImageIndex < Images.Count ? Images[CurrentImageIndex] : null;
        public void UpdateVisibleImages()
        {
            VisibleImages.Clear();
            foreach (var image in Images.Skip(CurrentImageIndex).Take(3))
            {
                VisibleImages.Add(image.Path);
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        private BitmapImage LoadBitmapImage()
        {
            if (CurrentImage == null || string.IsNullOrWhiteSpace(CurrentImage.Path)) return null;
            string path = Path.Combine(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..")), CurrentImage.Path.Replace("/", "\\"));
            if (!File.Exists(path)) return null;
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            return bitmap;
        }
        public BitmapImage CurrentBitmapImage
        {
            get
            {
                return LoadBitmapImage();
            }
        }

        private BitmapImage _currentBitmapImage;
        public BitmapImage CurrentBitmapImage0
        {
            get
            {
                if (_currentBitmapImage != null) return _currentBitmapImage;
                _currentBitmapImage = LoadBitmapImage();
                return _currentBitmapImage;
            }
            set
            {
                _currentBitmapImage = value; OnPropertyChanged(nameof(CurrentBitmapImage0));
            }
        }

        public static AccommodationDTOGuest FromModel(Accommodation acc)
        {
            var dto = new AccommodationDTOGuest
            {
                Id = acc.Id,
                Name = acc.Name,
                Location = LocationDTO.FromModel(acc.Location),
                Type = AccommodationTypeDTO.FromModel(acc.Type),
                CurrentBitmapImage0 = acc.CurrentBitmapImage,
                CurrentImageIndex = acc.CurrentImageIndex,
                MaxGuests = acc.MaxGuests,
                MinDays = acc.MinReservationDays,
                IsFavorite = acc.IsFavorite,
                Rating = acc.Rating,
                Images = acc.Images?.Select(ImageDTO.FromModel).ToList() ?? new List<ImageDTO>()

            };
            dto.UpdateVisibleImages();
            return dto;
        }
    }
}
