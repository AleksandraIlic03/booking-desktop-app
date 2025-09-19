using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.OwnerModel;
using BookingApp.Model;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Media.Imaging;
using System;
using System.Linq;
using System.IO;
using System.Collections.ObjectModel;
public class AccommodationDTO : INotifyPropertyChanged
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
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
            _currentImageIndex = value;
            OnPropertyChanged(nameof(CurrentImage));
            OnPropertyChanged(nameof(CurrentBitmapImage));
            UpdateVisibleImages();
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
    public BitmapImage CurrentBitmapImage
    {
        get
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
    }
    public static AccommodationDTO FromModel(Accommodation accommodation)
    {
        if (accommodation == null) return null;

        var dto = new AccommodationDTO
        {
            Id = accommodation.Id,
            Name = accommodation.Name,
            Location = LocationDTO.FromModel(accommodation.Location),
            Type = AccommodationTypeDTO.FromModel(accommodation.Type),
            Images = accommodation.Images?
                            .Select(img => ImageDTO.FromModel(img))
                            .ToList()
                      ?? new List<ImageDTO>()
        };

        // Postavi CurrentImageIndex na prvu sliku
        if (dto.Images != null && dto.Images.Count > 0)
            dto.CurrentImageIndex = 0;
        return dto;

    }
}
