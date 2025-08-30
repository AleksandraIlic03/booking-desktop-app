using BookingApp.Model;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Utill;
using BookingApp.Model.OwnerModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Service.OwnerService;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace BookingApp.View
{
    public partial class GuestView : UserControl, INotifyPropertyChanged
    {
        private readonly User _user;
        private readonly WebHostWindow _hostWindow;

        private SearchParametersDTO _searchParameters;
        public SearchParametersDTO SearchParameters
        {
            get => _searchParameters;
            set
            {
                _searchParameters = value;
                OnPropertyChanged(nameof(SearchParameters));
            }
        }
        public ObservableCollection<Accommodation> _favoriteAccommodations { get; set; }

        private AccommodationService _accommodationService = new AccommodationService();
        public ICommand SearchCommand { get; }

        public GuestView(User user)
        {
            InitializeComponent();
            _user = user;
            UsernameTextBlock.Text = $"{_user.Username}";

            SearchParameters = new SearchParametersDTO();
            SearchCommand = new RelayCommand<object>(_ => OpenSearchResults());

            DataContext = this;

            LoadFavoriteAccommodations();
        }

        private void OpenSearchResults()
        {
            var searchControl = new DisplaySearchAccommodation(_user, Window.GetWindow(this) as WebHostWindow, SearchParameters);
            (Window.GetWindow(this) as WebHostWindow).NavigateTo(searchControl);
        }
        private void LoadFavoriteAccommodations()
        {
            var accommodations = _accommodationService.GetAll();

            foreach (var accommodation in accommodations)
            {
                _accommodationService.LoadImages(accommodation);
            }

            _favoriteAccommodations = new ObservableCollection<Accommodation>(
                accommodations.Where(a => a.IsFavorite)
            );

            DataContext = this;
        }
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                var displaySearch = new DisplaySearchAccommodation(_user, hostWindow, SearchParameters);
                hostWindow.NavigateTo(displaySearch);
            }
        }
        private void Home_Click(object sender, RoutedEventArgs e)
        {
            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                var guestView = new GuestView(_user);
                hostWindow.NavigateTo(guestView);
            }
        }
        private void YourReservations_Click(object sender, RoutedEventArgs e)
        {
            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                var displayReservations = new DisplayReservationsView(_user, hostWindow);
                hostWindow.NavigateTo(displayReservations);
            }
        }
        private void Reviews_Click(object sender, RoutedEventArgs e)
        {
            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                var displayReviewView = new DisplayReviewView(_user, hostWindow);
                hostWindow.NavigateTo(displayReviewView);
            }
        }
        private void UserMenuButton_Click(object sender, RoutedEventArgs e)
        {
            UserContextMenu.PlacementTarget = UserMenuButton;
            UserContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            UserContextMenu.IsOpen = true;
        }
        private void LogOut_Click(object sender, RoutedEventArgs e)
        {
            var signInForm = new SignInForm();
            signInForm.Show();

            Window.GetWindow(this)?.Close();
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchParameters = new SearchParametersDTO();
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
