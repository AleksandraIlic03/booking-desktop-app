using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.ViewModels.TouristViewModel
{
    public class TourSearchViewModel : INotifyPropertyChanged
    {
        private readonly TourRepository _repository;
        public ObservableCollection<TourDTO> Tours { get; } = new();
        public ObservableCollection<TourDTO> FilteredTours { get; } = new();

        public ObservableCollection<CultureInfo> Languages { get; }
        public UserDTO CurrentUser { get; }

        public TourSearchViewModel(UserDTO user)
        {
            CurrentUser = user;
            _repository = new TourRepository();
            foreach (var t in _repository.GetAll()) { Tours.Add(new TourDTO(t)); FilteredTours.Add(new TourDTO(t)); }
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures));
        }

        private CultureInfo _selectedLanguage;
        public CultureInfo SelectedLanguage
        {
            get => _selectedLanguage;
            set { _selectedLanguage = value; OnPropertyChanged(); }
        }

        private string _city;
        public string City { get => _city; set { _city = value; OnPropertyChanged(); } }

        private string _country;
        public string Country { get => _country; set { _country = value; OnPropertyChanged(); } }

        private string _capacity;
        public string Capacity { get => _capacity; set { _capacity = value; OnPropertyChanged(); } }

        private string _durationHours;
        public string DurationHours { get => _durationHours; set { _durationHours = value; OnPropertyChanged(); } }

        private string _durationMinutes;
        public string DurationMinutes { get => _durationMinutes; set { _durationMinutes = value; OnPropertyChanged(); } }

        public void Search()
        {
            FilteredTours.Clear();
            var allTours = _repository.GetAll();

            int.TryParse(Capacity, out var capacityValue);
            int.TryParse(DurationHours, out var hours);
            int.TryParse(DurationMinutes, out var minutes);

            var filtered = allTours.Where(a =>
                (string.IsNullOrEmpty(City) || a.Location.City.Contains(City, System.StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(Country) || a.Location.Country.Contains(Country, System.StringComparison.OrdinalIgnoreCase)) &&
                (capacityValue == 0 || capacityValue <= a.Capacity) &&
                ((hours == 0 || hours <= a.Duration.Hours) &&
                 (minutes == 0 || minutes <= a.Duration.Minutes)) &&
                (SelectedLanguage == null || SelectedLanguage.ToString() == a.Language.ToString())
            );

            foreach (var tour in filtered) FilteredTours.Add(new TourDTO(tour));
        }

        public void Reset()
        {
            City = Country = Capacity = DurationHours = DurationMinutes = string.Empty;
            SelectedLanguage = null;
            FilteredTours.Clear();
            foreach (var t in Tours) FilteredTours.Add(t);
        }

        public void SearchAltTours(string country, Tour excludedTour)
        {
            FilteredTours.Clear();
            var allTours = _repository.GetAll()
                .Where(a => a.Location.Country.Contains(country) && a.Id != excludedTour.Id);
            foreach (var tour in allTours) FilteredTours.Add(new TourDTO(tour));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}