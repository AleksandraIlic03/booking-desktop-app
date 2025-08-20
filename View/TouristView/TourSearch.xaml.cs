using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourSearch.xaml
    /// </summary>
    public partial class TourSearch : Window
    {
        public static ObservableCollection<Tour> Tours { get; set; } = new();
        public static ObservableCollection<Tour> FilteredTours { get; set; } = new();
        public Tour SelectedTour { get; set; }
        public User CurrentUser { get; set; }

        private readonly TourRepository _repository;

        public TourSearch(User user)
        {
            Title = "See and search for tours";
            InitializeComponent();
            DataContext = this;
            CurrentUser = user;
            _repository = new TourRepository();
            Tours = new ObservableCollection<Tour>(_repository.GetAll());
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures));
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

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            FilteredTours.Clear();
            var allTours = _repository.GetAll();

            var capacityValue = string.IsNullOrEmpty(Capacity) ? 0 : Int32.Parse(Capacity);
            var durationHoursValue = string.IsNullOrEmpty(DurationHours) ? 0 : Int32.Parse(DurationHours);
            var durationMinutesValue = string.IsNullOrEmpty(DurationMinutes) ? 0 : Int32.Parse(DurationMinutes);

            var filtered = allTours.Where(a =>
                (string.IsNullOrEmpty(City) || a.Location.City.ToLower().Contains(City.ToLower())) &&
                (string.IsNullOrEmpty(Country) || a.Location.Country.ToLower().Contains(Country.ToLower())) &&
                (capacityValue == 0 || capacityValue <= a.Capacity) &&
                ((durationHoursValue == 0 || durationHoursValue <= a.Duration.Hours) &&
                (durationMinutesValue == 0 || durationMinutesValue <= a.Duration.Minutes)) &&
                (SelectedLanguage == null || string.IsNullOrEmpty(SelectedLanguage.ToString()) || SelectedLanguage.ToString().Equals(a.Language.ToString()))
            );

            foreach (var acc in filtered)
                FilteredTours.Add(acc);

            TourDisplay.ItemsSource = FilteredTours;
        }

        public void SearchAltTours(string country, Tour excludedTour)
        {
            var allTours = _repository.GetAll();
            var filtered = allTours.Where(a => a.Location.Country.Contains(country));
            filtered = filtered.Where(a => a.Id != excludedTour.Id);
            foreach (var acc in filtered)
                FilteredTours.Add(acc); 

            TourDisplay.ItemsSource = FilteredTours;
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            CityEntryBox.Text = "";
            CountryEntryBox.Text = "";
            HoursEntryBox.Text = "";
            MinutesEntryBox.Text = "";
            LanguageComboBox.SelectedIndex = -1;
            CapacityEntryBox.Text = "";
            TourDisplay.ItemsSource = Tours;
        }

        private void Reserve_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTour == null)
            {
                MessageBox.Show("No tour selected.");
                return;
            }

            if (TourDisplay.SelectedItem is Tour selectedTour)
            {
                SelectedTour = selectedTour;
                var reservationWindow = new TourReservation(SelectedTour);
                reservationWindow.Owner = this;
                reservationWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a tour to reserve.");
            }
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            TouristHome touristHome = new TouristHome(CurrentUser);
            touristHome.Show();
            Close();
        }
    }
}
