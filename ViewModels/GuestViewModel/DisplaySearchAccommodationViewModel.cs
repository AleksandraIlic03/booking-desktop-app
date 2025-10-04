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
        private readonly SearchService _searchService = new SearchService();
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
                _accommodationService.ToggleFavorite(selectedAccommodation.Id);
                selectedAccommodation.IsFavorite = !selectedAccommodation.IsFavorite;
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
            var filtered = _searchService.Search(Accommodations, parameters);

            FilteredAccommodations.Clear();
            foreach (var acc in filtered)
                FilteredAccommodations.Add(AccommodationDTOGuest.FromModel(acc));
        }
        
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
