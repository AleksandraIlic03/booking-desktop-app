using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Service.GuestService;
using BookingApp.Service.OwnerService;
using BookingApp.Utill;
using OxyPlot;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuestViewModel
{
    class SearchAnytimeAnywhereViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly SearchService _serviceSearch = new SearchService();
        private readonly ChartService _chartService = new ChartService();
        public ObservableCollection<Accommodation> Accommodations = new ObservableCollection<Accommodation>();
        private ObservableCollection<AccommodationDTOGuest> _filteredAccommodations = new();

        public ObservableCollection<AccommodationDTOGuest> FilteredAccommodations
        {
            get => _filteredAccommodations;
            set
            {
                _filteredAccommodations = value;
                OnPropertyChanged();
            }
        }
        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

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
        private SearchParametersDTO _lastSearchParameters;
        public SearchParametersDTO LastSearchParameters
        {
            get => _lastSearchParameters;
            set
            {
                _lastSearchParameters = value;
                StatusMessage = string.Empty;
                OnPropertyChanged(nameof(LastSearchParameters));
            }
        }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand AddToFavoritesCommand { get; }

        public SearchAnytimeAnywhereViewModel(SearchParametersDTO parameters, User user)
        {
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
            var validation = _reservationService.ValidateSearchParameters(parameters);
            if (!validation.IsValid)
            {
                StatusMessage = validation.ErrorMessage;
                return;
            }
            StatusMessage = string.Empty;

            try
            {
                var filtered = _serviceSearch.SearchAA(Accommodations, parameters);
                FilteredAccommodations.Clear();
                foreach (var acc in filtered)
                    FilteredAccommodations.Add(AccommodationDTOGuest.FromModel(acc));
            }
            catch (ArgumentException ex)
            {
                StatusMessage = ex.Message;
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
