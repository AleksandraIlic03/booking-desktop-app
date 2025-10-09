using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.OwnerModel;
using BookingApp.Service.GuestService.Helper;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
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

        private LocationDTO _location = new();
        public LocationDTO Location { get => _location; set => SetProperty(ref _location, value); }

        private bool _isFavorite;
        public bool IsFavorite { get => _isFavorite; set => SetProperty(ref _isFavorite, value); }

        private AccommodationTypeDTO _type = new();
        public AccommodationTypeDTO Type { get => _type; set => SetProperty(ref _type, value); }

        public string[] ImagePaths { get; set; } = [];
        public List<ImageDTO> Images { get; set; } = [];

        private int _currentImageIndex;
        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                if (SetProperty(ref _currentImageIndex, value))
                {
                    OnPropertyChanged(nameof(CurrentImage));
                    OnPropertyChanged(nameof(CurrentBitmapImage));
                    UpdateVisibleImages();
                }
            }
        }

        public ObservableCollection<string> VisibleImages { get; set; } = new();

        private int _maxGuests;
        public int MaxGuests { get => _maxGuests; set => SetProperty(ref _maxGuests, value); }

        private int _minDays;
        public int MinDays { get => _minDays; set => SetProperty(ref _minDays, value); }

        private int _cancelDeadline;
        public int CancelDeadline { get => _cancelDeadline; set => SetProperty(ref _cancelDeadline, value); }

        public ImageDTO CurrentImage =>
            Images != null && Images.Count > 0 && CurrentImageIndex < Images.Count
                ? Images[CurrentImageIndex]
                : null;

        public BitmapImage CurrentBitmapImage => ImageHelper.LoadBitmapImage(CurrentImage);

        public void UpdateVisibleImages()
        {
            VisibleImages.Clear();
            foreach (var path in ImageHelper.GetVisibleImages(Images, CurrentImageIndex))
                VisibleImages.Add(path);
        }

        protected bool SetProperty<T>(ref T field, T value, string name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(name ?? string.Empty);
            return true;
        }

        public static AccommodationDTOGuest FromModel(Accommodation acc)
        {
            var dto = new AccommodationDTOGuest
            {
                Id = acc.Id,
                Name = acc.Name,
                Location = LocationDTO.FromModel(acc.Location),
                Type = AccommodationTypeDTO.FromModel(acc.Type),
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

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

}
