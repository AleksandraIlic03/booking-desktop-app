using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Utill;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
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
            ViewTourCommand = new RelayCommand<TourDTO>(OpenTourDetails);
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

        private int _capacity = 1;
        public int Capacity { get => _capacity; set { _capacity = value; OnPropertyChanged(); } }

        private int _durationHours = 0;
        public int DurationHours { get => _durationHours; set { _durationHours = value; OnPropertyChanged(); } }

        private int _durationMinutes = 0;
        public int DurationMinutes { get => _durationMinutes; set { _durationMinutes = value; OnPropertyChanged(); } }

        public void Search()
        {
            FilteredTours.Clear();
            var allTours = _repository.GetAll();

            var filtered = allTours.Where(a =>
                (string.IsNullOrEmpty(City) || a.Location.City.Contains(City, System.StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(Country) || a.Location.Country.Contains(Country, System.StringComparison.OrdinalIgnoreCase)) &&
                (Capacity == 0 || Capacity <= a.Capacity) &&
                ((DurationHours == 0 || DurationHours <= a.Duration.Hours) &&
                 (DurationMinutes == 0 || DurationMinutes <= a.Duration.Minutes)) &&
                (SelectedLanguage == null || SelectedLanguage.ToString() == a.Language.ToString())
            );

            foreach (var tour in filtered) FilteredTours.Add(new TourDTO(tour));
        }

        public void Reset()
        {
            City = Country = string.Empty;
            DurationHours = DurationMinutes = 0;
            Capacity = 1;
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

        public ICommand ViewTourCommand { get; }

        public void OpenTourDetails(TourDTO tour)
        {
            if (tour == null) return;
            var detailsWindow = new View.TourReservation(tour);
            detailsWindow.Owner = Application.Current.MainWindow;
            detailsWindow.ShowDialog();
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}