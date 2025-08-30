using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using BookingApp.Utill;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplaySearchAccommodationViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly User _user;
        public ObservableCollection<Accommodation> Accommodations { get; set; }
        public ObservableCollection<Accommodation> FilteredAccommodations { get; set; }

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

        public DisplaySearchAccommodationViewModel(SearchParametersDTO parameters, User user)
        {
            _user = user;
            LastSearchParameters = parameters;
            if(parameters.Type != null)
                LastSearchParameters.Type = char.ToUpper(parameters.Type[0]) + parameters.Type.Substring(1);
            LoadAccommodations();

            SearchCommand = new RelayCommand<object>(_ => ApplySearch(LastSearchParameters));
            RefreshCommand = new RelayCommand<object>(_ => Refresh());
        }
        public void LoadAccommodations()
        {
            var accommodations = _accommodationService.GetAll();
            foreach (var accommodation in accommodations)
            {
                _accommodationService.LoadImages(accommodation);
            }
            FilteredAccommodations = new ObservableCollection<Accommodation>(accommodations);
            Accommodations = new ObservableCollection<Accommodation>(accommodations);

            ApplySearch(LastSearchParameters);

            OnPropertyChanged(nameof(FilteredAccommodations));
        }
        public void ApplySearch(SearchParametersDTO parameters)
        {
            var filtered = Accommodations.Where(a =>
                Matches(x => x.Name, a, parameters.Name) &&
                Matches(x => x.Location?.City, a, parameters.City) &&
                Matches(x => x.Location?.Country, a, parameters.Country) &&
                Matches(x => x.Type?.Name, a, parameters.Type) &&
                MatchesGuests(a, parameters.Guests) &&
                MatchesDays(a, parameters.Days)
            ).ToList();

            FilteredAccommodations.Clear();
            foreach (var acc in filtered)
                FilteredAccommodations.Add(acc);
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
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
