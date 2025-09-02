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
    public string TypeName { get; set; }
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
}
