using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;

public class AccommodationDTO : INotifyPropertyChanged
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

    public void ShowNextImage() => CurrentImageIndex++;
    public void ShowPreviousImage() => CurrentImageIndex--;

    private List<ImageDTO> _images = new List<ImageDTO>();
    public List<ImageDTO> Images
    {
        get => _images;
        set
        {
            if (_images != value)
            {
                _images = value ?? new List<ImageDTO>();
                OnPropertyChanged(nameof(Images));
                OnPropertyChanged(nameof(CurrentImage));
                OnPropertyChanged(nameof(CurrentBitmapImage));
            }
        }
    }
    public void InitializeImages()
    {
        if (Images == null || !Images.Any()) return;

        CurrentImageIndex = 0;
        UpdateVisibleImages();
        OnPropertyChanged(nameof(CurrentImage));
        OnPropertyChanged(nameof(CurrentBitmapImage));
    }
    private int _currentImageIndex = 0;
    public int CurrentImageIndex
    {
        get => _currentImageIndex;
        set
        {
            if (Images == null || !Images.Any()) return;
            var newIndex = (value + Images.Count) % Images.Count;
            if (_currentImageIndex != newIndex)
            {
                _currentImageIndex = newIndex;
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
    public ImageDTO CurrentImage => Images != null && Images.Count > 0 && CurrentImageIndex < Images.Count
        ? Images[CurrentImageIndex]
        : null;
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
    public static AccommodationDTO FromModel(Accommodation acc)
    {
        return new AccommodationDTO
        {
            Id = acc.Id,
            Name = acc.Name,
            CurrentBitmapImage0 = acc.CurrentBitmapImage,
            Location = LocationDTO.FromModel(acc.Location),
            Type = AccommodationTypeDTO.FromModel(acc.Type),
            MaxGuests = acc.MaxGuests,
            MinDays = acc.MinReservationDays,
            IsFavorite = acc.IsFavorite,
            Rating = acc.Rating
        };
    }
}