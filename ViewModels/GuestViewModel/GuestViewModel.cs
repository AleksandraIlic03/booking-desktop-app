using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Service.GuestService.Helper;
using BookingApp.Service.OwnerService;
using BookingApp.Utill;
using BookingApp.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuestViewModel
{
    public class GuestViewModel : INotifyPropertyChanged
    {
        private readonly User _user;
        private readonly WebHostWindow _hostWindow;
        private readonly InProgressRepository _inProgressRepository = new InProgressRepository();
        private readonly AccommodationService _accommodationService = new AccommodationService();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public bool HasInProgressReservation { get; set; }
        public ICommand ScrollLeftCommand { get; }
        public ICommand ScrollRightCommand { get; }

        public event Action ScrollLeft;
        public event Action ScrollRight;

        private SearchParametersDTO _searchParameters;
        public SearchParametersDTO SearchParameters
        {
            get => _searchParameters;
            set
            {
                _searchParameters = value;
                OnPropertyChanged();
            }
        }
        private AccommodationDTOGuest _lastViewedAccommodation;
        public AccommodationDTOGuest LastViewedAccommodation
        {
            get => _lastViewedAccommodation;
            set
            {
                _lastViewedAccommodation = value;
                OnPropertyChanged();
            }
        }
        public ICommand ContinueInProgressCommand { get; }
        public ICommand LastViewedCommand { get; }
        public ICommand FavoriteAccommodationCommand { get; }
        public ICommand ToggleFavoriteCommand { get; }


        public GuestViewModel(User user, WebHostWindow hostWindow)
        {
            _user = user;
            _hostWindow = hostWindow;

            SearchParameters = new SearchParametersDTO();
            LoadFavoriteAccommodations();
            LoadLastViewedAccommodation();
            CheckForInProgressReservation();

            SearchParameters.StartDate = DateTime.Today;
            SearchParameters.EndDate = DateTime.Today.AddDays(30);

            ContinueInProgressCommand = new RelayCommand<object>(_ => ContinueInProgress());
            LastViewedCommand = new RelayCommand<object>(_ => LastViewed());
            FavoriteAccommodationCommand = new RelayCommand<Accommodation>(FavoriteAccommodation);
            ToggleFavoriteCommand = new RelayCommand<Accommodation>(ToggleFavorite);

            ScrollLeftCommand = new RelayCommand<object>(_ => ScrollLeft?.Invoke());
            ScrollRightCommand = new RelayCommand<object>(_ => ScrollRight?.Invoke());
        }
        private void ToggleFavorite(Accommodation accommodation)
        {
            if (accommodation != null)
            {
                accommodation.IsFavorite = !accommodation.IsFavorite;
                _accommodationService.Update(accommodation);
                if (accommodation.IsFavorite)
                {
                    if (!FavoriteAccommodations.Contains(accommodation))
                        FavoriteAccommodations.Add(accommodation);
                }
                else
                    FavoriteAccommodations.Remove(accommodation);
            }
        }
        private void LoadFavoriteAccommodations()
        {
            var accommodations = _accommodationService.GetAllRating();
            foreach (var accommodation in accommodations)
            {
                _accommodationService.LoadImages(accommodation);
            }
            FavoriteAccommodations = new ObservableCollection<Accommodation>(
                accommodations.Where(a => a.IsFavorite)
            );
        }
        private void LoadLastViewedAccommodation()
        {
            if (_user.LastViewedAccommodationId.HasValue)
            {
                var acc = _accommodationService.GetById(_user.LastViewedAccommodationId.Value);
                _accommodationService.LoadImages(acc);
                LastViewedAccommodation = AccommodationDTOGuest.FromModel(acc);
            }
            else
            {
                LastViewedAccommodation = null;
            }
        }
        private void ContinueInProgress()
        {
            var inProgressReservation = _inProgressRepository.LoadLast(_user.Id);
            var res = AccommodationReservationDTO.FromDTO(inProgressReservation);
            var acc = _accommodationService.GetById(res.AccommodationId);
            _accommodationService.LoadImages(acc);
            if(inProgressReservation.Id == 0)
                NavigationHelper.Navigate(_hostWindow, host => new BookAnytimAnywhere(acc, _user, host, true, SearchParameters));
            else
                NavigationHelper.Navigate(_hostWindow, host => new BookAccommodationView(acc, _user, host, true, SearchParameters));
        }
        private void LastViewed()
        {
            if (LastViewedAccommodation != null)
            {
                var acc = _accommodationService.GetById(LastViewedAccommodation.Id);
                _accommodationService.LoadImages(acc);
                if (SearchParameters.AdvanceSearch)
                    NavigationHelper.Navigate(_hostWindow, host => new BookAnytimAnywhere(acc, _user, host, true, SearchParameters));
                else
                    NavigationHelper.Navigate(_hostWindow, host => new BookAccommodationView(acc, _user, host, true, SearchParameters));
            }
        }

        private void FavoriteAccommodation(Accommodation selectedAccommodation)
        {
            var acc = _accommodationService.GetById(selectedAccommodation.Id);
            _accommodationService.LoadImages(acc);
            NavigationHelper.Navigate(_hostWindow, host => new BookAccommodationView(acc, _user, host, false, SearchParameters));
        }
        private void CheckForInProgressReservation()
        {
            HasInProgressReservation = _inProgressRepository.LoadLast(_user.Id) != null;
        }
        public ObservableCollection<Accommodation> FavoriteAccommodations { get; set; }
    }
}
