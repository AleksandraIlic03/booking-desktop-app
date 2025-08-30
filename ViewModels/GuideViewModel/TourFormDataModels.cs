using BookingApp.Model.GuideModel;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.ViewModel
{
    public class TourBasicInfo : INotifyPropertyChanged
    {
        private string _tourName;
        public string TourName
        {
            get => _tourName;
            set => SetProperty(ref _tourName, value);
        }

        private string _city;
        public string City
        {
            get => _city;
            set => SetProperty(ref _city, value);
        }

        private string _country;
        public string Country
        {
            get => _country;
            set => SetProperty(ref _country, value);
        }

        private string _description;
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        private CultureInfo _selectedLanguage;
        public CultureInfo SelectedLanguage
        {
            get => _selectedLanguage;
            set => SetProperty(ref _selectedLanguage, value);
        }

        private string _capacity;
        public string Capacity
        {
            get => _capacity;
            set => SetProperty(ref _capacity, value);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    public class TourDuration : INotifyPropertyChanged
    {
        private string _durationHours;
        public string DurationHours
        {
            get => _durationHours;
            set => SetProperty(ref _durationHours, value);
        }

        private string _durationMinutes;
        public string DurationMinutes
        {
            get => _durationMinutes;
            set => SetProperty(ref _durationMinutes, value);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class KeyPointsManager : INotifyPropertyChanged
    {
        private string _newKeyPoint;
        public string NewKeyPoint
        {
            get => _newKeyPoint;
            set => SetProperty(ref _newKeyPoint, value);
        }

        public ObservableCollection<KeyPoint> KeyPoints { get; } = new();

        public void AddKeyPoint()
        {
            if (string.IsNullOrWhiteSpace(NewKeyPoint)) return;

            KeyPoints.Add(new KeyPoint { Order = KeyPoints.Count + 1, Name = NewKeyPoint });
            NewKeyPoint = "";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class StartTimesManager : INotifyPropertyChanged
    {
        public DateTime? NewDate { get; set; } = DateTime.Today;

        private string _newHour;
        public string NewHour
        {
            get => _newHour;
            set => SetProperty(ref _newHour, value);
        }

        private string _newMinute;
        public string NewMinute
        {
            get => _newMinute;
            set => SetProperty(ref _newMinute, value);
        }

        public ObservableCollection<DateTime> StartTimes { get; } = new();

        public void AddStartTime()
        {
            if (!NewDate.HasValue || !int.TryParse(NewHour, out int h) || !int.TryParse(NewMinute, out int m))
                return;

            var dateTime = NewDate.Value.Date.AddHours(h).AddMinutes(m);
            StartTimes.Add(dateTime);

            var sorted = StartTimes.OrderBy(x => x).ToList();
            StartTimes.Clear();
            foreach (var time in sorted)
                StartTimes.Add(time);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ImagePathsManager : INotifyPropertyChanged
    {
        private string _newImagePath;
        public string NewImagePath
        {
            get => _newImagePath;
            set => SetProperty(ref _newImagePath, value);
        }

        public ObservableCollection<string> ImagePaths { get; } = new();

        public void AddImagePath()
        {
            if (string.IsNullOrWhiteSpace(NewImagePath)) return;

            ImagePaths.Add(NewImagePath);
            NewImagePath = "";
        }

        public void BrowseForImage()
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select Image",
                Filter = "Image files (*.jpg,*.jpeg,*.png,*.bmp,*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*",
                FilterIndex = 1,
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == true)
            {
                NewImagePath = openFileDialog.FileName;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}