using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Service.GuestService;
using BookingApp.Service.OwnerService;
using BookingApp.Utill;
using BookingApp.Utill.OwnerUtill;
using BookingApp.View;
using OxyPlot;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplaySearchAccommodationViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly User _user;
        public ObservableCollection<Accommodation> Accommodations = new ObservableCollection<Accommodation>();
        private ObservableCollection<AccommodationDTOGuest> _filteredAccommodations = new();
        private readonly ChartService _chartService = new ChartService();

        private PlotModel _mostVisitedPlacesPlot;
        public PlotModel MostVisitedPlacesPlot
        {
            get => _mostVisitedPlacesPlot;
            set
            {
                _mostVisitedPlacesPlot = value;
                OnPropertyChanged(nameof(MostVisitedPlacesPlot));
            }
        }
        public ObservableCollection<AccommodationDTOGuest> FilteredAccommodations
        {
            get => _filteredAccommodations;
            set
            {
                _filteredAccommodations = value;
                OnPropertyChanged();
            }
        }
        private SearchParametersDTO _lastSearchParameters;
        public SearchParametersDTO LastSearchParameters
        {
            get => _lastSearchParameters;
            set
            {
                _lastSearchParameters = value;
                OnPropertyChanged(nameof(LastSearchParameters));
            }
        }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand AddToFavoritesCommand { get; }
        public DisplaySearchAccommodationViewModel(SearchParametersDTO parameters, User user)
        {
            _user = user;
            LastSearchParameters = parameters;
            if (parameters.Type != null)
                LastSearchParameters.Type = char.ToUpper(parameters.Type[0]) + parameters.Type.Substring(1);
            LoadAccommodations();
            MostVisitedPlacesPlot = _chartService.LoadMostVisitedPlaces();

            SearchCommand = new RelayCommand<object>(_ => ApplySearch(LastSearchParameters));
            AddToFavoritesCommand = new RelayCommand<object>(p =>
            {
                AddToFavorites(p);
            });

        }
        private void AddToFavorites(object parameter)
        {
            if (parameter is AccommodationDTOGuest selectedAccommodation)
            {
                selectedAccommodation.IsFavorite = !selectedAccommodation.IsFavorite;
                var acc = _accommodationService.GetById(selectedAccommodation.Id);
                acc.IsFavorite = !acc.IsFavorite;
                _accommodationService.Update(acc);
            }
        }

        public void LoadAccommodations()
        {
            var accommodations = _accommodationService.GetAllRating();
            foreach (var accommodation in accommodations)
            {
                _accommodationService.LoadImages(accommodation);
                FilteredAccommodations.Add(AccommodationDTOGuest.FromModel(accommodation));
                Accommodations.Add(accommodation);
            }
            ApplySearch(LastSearchParameters);

            OnPropertyChanged(nameof(FilteredAccommodations));
        }
        public void ApplySearch(SearchParametersDTO parameters)
        {
            var filtered = Accommodations
                .Where(a => Matches(x => x.Name, a, parameters.Name))
                .Where(a => Matches(x => x.Location?.City, a, parameters.City))
                .Where(a => Matches(x => x.Location?.Country, a, parameters.Country))
                .Where(a => Matches(x => x.Type?.Name, a, parameters.Type))
                .Where(a => MatchesGuests(a, parameters.Guests))
                .Where(a => MatchesDays(a, parameters.Days))
                .ToList();

            FilteredAccommodations.Clear();
            foreach (var acc in filtered)
                FilteredAccommodations.Add(AccommodationDTOGuest.FromModel(acc));
        }
        private bool Matches<T>(Func<Accommodation, T> selector, Accommodation a, T value)
        {
            if (EqualityComparer<T>.Default.Equals(value, default))
                return true;

            var selected = selector(a);

            if (typeof(T) == typeof(string))
            {
                string SafeToLower(string s) => s?.ToLower() ?? "";
                return string.IsNullOrEmpty(SafeToLower(value as string)) || SafeToLower(selected as string).Contains(SafeToLower(value as string));
            }

            return EqualityComparer<T>.Default.Equals(selected, value);
        }
        private bool MatchesGuests(Accommodation a, int guests) =>
            guests == 0 || guests <= a.MaxGuests;
        private bool MatchesDays(Accommodation a, int days) =>
            days == 0 || days >= a.MinReservationDays;
        public void Refresh()
        {
            LastSearchParameters = new SearchParametersDTO();
            FilteredAccommodations.Clear();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
