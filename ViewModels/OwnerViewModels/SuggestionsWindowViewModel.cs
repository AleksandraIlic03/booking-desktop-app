using BookingApp.Model.OwnerModel;
using BookingApp.Model.GuestModel;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Utill;
using System.Windows.Input;
namespace BookingApp.ViewModels
{
    public class LocationSuggestion : INotifyPropertyChanged
    {
        private string _locationName;
        private int _numberOfReservations;
        private double _occupancyPercentage;
        private bool _suggestOpen;
        public string LocationName
        {
            get => _locationName;
            set { _locationName = value; OnPropertyChanged(nameof(LocationName)); }
        }
        public int NumberOfReservations
        {
            get => _numberOfReservations;
            set { _numberOfReservations = value; OnPropertyChanged(nameof(NumberOfReservations)); }
        }
        public double OccupancyPercentage
        {
            get => _occupancyPercentage;
            set { _occupancyPercentage = value; OnPropertyChanged(nameof(OccupancyPercentage)); OnPropertyChanged(nameof(OccupancyPercentageText)); }
        }
        public bool SuggestOpen
        {
            get => _suggestOpen;
            set { _suggestOpen = value; OnPropertyChanged(nameof(SuggestOpen)); OnPropertyChanged(nameof(SuggestionText)); OnPropertyChanged(nameof(SuggestionTextt)); }
        }
        public string OccupancyPercentageText => $"{(int)OccupancyPercentage}%";
        public string SuggestionText => SuggestOpen ? "Otvori" : "Zatvori";
        public string SuggestionTextt => SuggestOpen ? "Predlog: Otvori smeštaj" : "Predlog: Zatvori smeštaj";
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    public class SuggestionsWindowViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<LocationSuggestion> OpenSuggestions { get; set; } = new();
        public ObservableCollection<LocationSuggestion> CloseSuggestions { get; set; } = new();
        private readonly AccommodationRepository _accommodationRepository;
        private readonly ReservationRepository _reservationRepository;
        public SuggestionsWindowViewModel()
        {
            _accommodationRepository = new AccommodationRepository();
            _reservationRepository = new ReservationRepository();
            LoadSuggestions();
        }
      
        private void LoadSuggestions()
        {
            var accommodations = _accommodationRepository.GetAll();
            var allReservations = _reservationRepository.GetAll();
            var fromDate = DateTime.Now.AddDays(-30);
            var grouped = accommodations .Where(a => a.Location != null) .GroupBy(a => a.Location.City) .Select(g =>
                {
                    var cityReservations = GetReservationsForCity(g, allReservations, fromDate, accommodations);
                    double occupancy = CalculateOccupancy(cityReservations, accommodations);
                    return new LocationSuggestion
                    {
                        LocationName = g.Key,
                        NumberOfReservations = cityReservations.Count,
                        OccupancyPercentage = occupancy
                    };
                })
                .ToList();
            PopulateOpenCloseSuggestions(grouped);
        }
        private List<Reservation> GetReservationsForCity(
            IGrouping<string, Accommodation> cityGroup,
            IEnumerable<Reservation> allReservations,
            DateTime fromDate,
            IEnumerable<Accommodation> accommodations)
        {
            return cityGroup
                .SelectMany(a => allReservations
                    .Where(r => r.AccommodationId == a.Id && r.StartDate >= fromDate))
                .ToList();
        }
        private double CalculateOccupancy(
            IEnumerable<Reservation> reservations,
            IEnumerable<Accommodation> accommodations)
        {
            if (!reservations.Any()) return 0;
            var occupancyList = reservations.Select(r =>
            {
                var acc = accommodations.First(a => a.Id == r.AccommodationId);
                return (double)r.NumberOfGuests / acc.MaxGuests;
            });
            return occupancyList.Average() * 100;
        }
        private void PopulateOpenCloseSuggestions(List<LocationSuggestion> grouped)
        {
            var ranked = grouped.OrderByDescending(x => x.NumberOfReservations) .ThenByDescending(x => x.OccupancyPercentage).ToList();
            OpenSuggestions = new ObservableCollection<LocationSuggestion>(
                ranked.Take(3).Select(x => { x.SuggestOpen = true; return x; })
            );
            CloseSuggestions = new ObservableCollection<LocationSuggestion>(
                grouped
                    .OrderBy(x => x.NumberOfReservations)
                    .ThenBy(x => x.OccupancyPercentage)
                    .Take(3)
                    .Select(x => { x.SuggestOpen = false; return x; })
            );
        }
        public IEnumerable<LocationSuggestion> Top3OpenSuggestions
            => OpenSuggestions.OrderByDescending(x => x.NumberOfReservations + x.OccupancyPercentage).Take(3);
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
  
}
