using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class TourForm : Window, INotifyPropertyChanged
    {
        private readonly TourRepository _repository;
        public Tour SelectedTour { get; set; }

        public int GuideId { get; set; }

        private string _tour_name;
        public string TourName
        {
            get => _tour_name;
            set
            {
                if (value != _tour_name)
                {
                    _tour_name = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _city;
        public string City
        {
            get => _city;
            set
            {
                if (value != _city)
                {
                    _city = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _country;
        public string Country
        {
            get => _country;
            set
            {
                if (value != _country)
                {
                    _country = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _description;
        public string Description
        {
            get => _description;
            set
            {
                if (value != _description)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<CultureInfo> Languages { get; }

        private CultureInfo _selected_language;
        public CultureInfo SelectedLanguage
        {
            get => _selected_language;
            set
            {
                if (value != _selected_language)
                {
                    _selected_language = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _capacity;
        public string Capacity
        {
            get => _capacity;
            set
            {
                if (value != _capacity)
                {
                    _capacity = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _duration_hours;
        public string DurationHours
        {
            get => _duration_hours;
            set
            {
                if (value != _duration_hours)
                {
                    _duration_hours = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _duration_minutes;
        public string DurationMinutes
        {
            get => _duration_minutes;
            set
            {
                if (value != _duration_minutes)
                {
                    _duration_minutes = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _new_key_point;
        public string NewKeyPoint
        {
            get => _new_key_point;
            set
            {
                if (value != _new_key_point)
                {
                    _new_key_point = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<KeyPoint> KeyPoints { get; } = new();

        private string _new_image_path;
        public string NewImagePath
        {
            get => _new_image_path;
            set
            {
                if (value != _new_image_path)
                {
                    _new_image_path = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<string> ImagePaths { get; } = new();

        public DateTime? NewDate { get; set; } = DateTime.Today;

        private string _new_hour;
        public string NewHour
        {
            get => _new_hour;
            set
            {
                if (value != _new_hour)
                {
                    _new_hour = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _new_minute;
        public string NewMinute
        {
            get => _new_minute;
            set
            {
                if (value != _new_minute)
                {
                    _new_minute = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<DateTime> StartTimes { get; } = new();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        public TourForm(int guideId)
        {
            InitializeComponent();
            Title = "Create new tour";
            DataContext = this;
            GuideId = guideId;
            _repository = new TourRepository();
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures));
            SelectedLanguage = CultureInfo.GetCultureInfo("en-US");
        }

        public TourForm(Tour selectedTour)
        {
            InitializeComponent();
            DataContext = this;
            Title = "View tour";
            NameBox.IsEnabled = false;
            HourBox.IsEnabled = false;
            MinuteBox.IsEnabled = false;
            CityBox.IsEnabled = false;
            CountryBox.IsEnabled = false;
            DescriptionBox.IsEnabled = false;
            LanguageBox.IsEnabled = false;
            CapacityBox.IsEnabled = false;
            NewKPBox.IsEnabled = false;
            DateBox.IsEnabled = false;
            DateHourBox.IsEnabled = false;
            DateMinuteBox.IsEnabled = false;
            NewImageBox.IsEnabled = false;
            btnAddKP.Visibility = Visibility.Collapsed;
            btnAddDate.Visibility = Visibility.Collapsed;
            btnAddImagePath.Visibility = Visibility.Collapsed;
            btnSave.Visibility = Visibility.Collapsed;

            SelectedTour = selectedTour;

            TourName = selectedTour.Name;
            City = selectedTour.Location.City;
            Country = selectedTour.Location.Country;
            Description = selectedTour.Description;
            Capacity = selectedTour.Capacity.ToString();
            DurationHours = selectedTour.Duration.Hours.ToString();
            DurationMinutes = selectedTour.Duration.Minutes.ToString();
            foreach (var kp in selectedTour.KeyPoints) KeyPoints.Add(kp);
            foreach (var st in selectedTour.StartTimes) StartTimes.Add(st);
            foreach (var ip in selectedTour.ImagePaths) ImagePaths.Add(ip);
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures));
            SelectedLanguage = selectedTour.Language;
            _repository = new TourRepository();
        }

        private void AddKeyPoint(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NewKeyPoint))
            {
                KeyPoints.Add(new KeyPoint { Order = KeyPoints.Count+1, Name = NewKeyPoint });
                NewKeyPoint = "";
                OnPropertyChanged(nameof(NewKeyPoint));
            }
        }

        private void AddStartTime(object sender, RoutedEventArgs e)
        {
            if (NewDate == null) return;
            if (int.TryParse(NewHour, out int h) && int.TryParse(NewMinute, out int m))
            {
                var dt = NewDate.Value.Date.AddHours(h).AddMinutes(m);
                StartTimes.Add(dt);
            }
        }

        private void AddImagePath(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NewImagePath))
            {
                ImagePaths.Add(NewImagePath);
                NewImagePath = "";
                OnPropertyChanged(nameof(NewImagePath));
            }
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            if (IsValid())
            {
                int capacity = int.Parse(Capacity);

                TimeSpan duration = new(int.Parse(DurationHours), int.Parse(DurationMinutes), 0);
                Location location = new Location { City = City, Country = Country };

                ImageRepository imageRepository = new ImageRepository();

                Tour newTour = new Tour(TourName, location, Description, SelectedLanguage, capacity, new(KeyPoints), new(StartTimes), duration, new(ImagePaths), GuideId);

                Tour saved_tour = _repository.Save(newTour);
                ScheduledToursView.Tours.Add(saved_tour);
                if (saved_tour.StartTimes.Any(dt => dt.Date == DateTime.Today))
                {
                    TodayToursView.TodayTours.Add(saved_tour);
                }
                Close();
            }
        }

        private void Cancel(object sender, RoutedEventArgs e) => Close();

        private bool IsValid()
        {
            while (true)
            {
                int error = 0;
                if (TourName == "" || TourName == null)
                {
                    MarkInvalid(NameBox, "Tour name is required");
                    error++;
                }
                else MarkValid(NameBox);

                if (City == "" || City == null)
                {
                    MarkInvalid(CityBox, "City is required");
                    error++;
                }
                else MarkValid(CityBox);

                if (Country == "" || Country == null)
                {
                    MarkInvalid(CountryBox, "Country is required");
                    error++;
                }
                else MarkValid(CountryBox);

                if (Capacity == "" || Capacity == null || !int.TryParse(Capacity, out int capacity))
                {
                    MarkInvalid(CapacityBox, "Tour capacity is required and must be a number");
                    error++;
                }
                else MarkValid(CapacityBox);

                if (KeyPoints.Count < 2)
                {
                    MarkInvalid(KeyPointBox, "There must be at least two key points(start and finsh)");
                    error++;
                }
                else MarkValid(KeyPointBox);

                if (StartTimes.Count <1)
                {
                    MarkInvalid(StartTimeBox, "There must be at least one start time of the tour");
                    error++;
                }
                else MarkValid(StartTimeBox);

                if (DurationHours == "" || DurationHours == null || !int.TryParse(DurationHours, out int hours))
                {
                    MarkInvalid(HourBox, "Tour duration is required and must be a number");
                    error++;
                }
                else MarkValid(HourBox);

                if (DurationMinutes == "" || DurationMinutes == null || !int.TryParse(DurationMinutes, out int minutes))
                {
                    MarkInvalid(MinuteBox, "Tour duration is required and must be a number");
                    error++;
                }
                else MarkValid(MinuteBox);

                if (error == 0)
                {
                    return true; 
                }
                return false;
            }
        }
        
        private void MarkInvalid(Control box, string toolTipMessage)
        {
            box.BorderBrush = Brushes.Red;
            box.BorderThickness = new Thickness(2);
            box.ToolTip = toolTipMessage;
        }
        private void MarkValid(Control box)
        {
            box.ClearValue(TextBox.BorderBrushProperty);
            box.ClearValue(TextBox.BorderThicknessProperty);
        }
    }
}
