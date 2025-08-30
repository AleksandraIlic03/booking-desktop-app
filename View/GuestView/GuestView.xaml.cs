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
using BookingApp.Service.GuestService.Helper;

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
        public GuestView(User user, WebHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            UsernameTextBlock.Text = $"{_user.Username}";

            SearchParameters = new SearchParametersDTO();

            DataContext = this;

            LoadFavoriteAccommodations();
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
            NavigationHelper.Navigate(this, host => new DisplaySearchAccommodation(_user, host, SearchParameters));
        }
        private void Home_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new GuestView(_user, host));
        }
        private void YourReservations_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayReservationsView(_user, host));
        }
        private void Reviews_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayReviewView(_user, host));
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
        private void Close_Click(object sender, RoutedEventArgs e) => Window.GetWindow(this)?.Close();
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchParameters = new SearchParametersDTO();
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
