using BookingApp.Model;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Utill;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Model.GuestModel;


namespace BookingApp.View
{
    public partial class GuestView : UserControl
    {
        private readonly User _user;
        private readonly WebHostWindow _hostWindow;
        public ObservableCollection<Accommodation> _favoriteAccommodations { get; set; }

        private AccommodationRepository accommodationRepository = new AccommodationRepository();
        private ImageRepository imageRepository = new ImageRepository();

        public string NameSearch { get; set; }
        public string CitySearch { get; set; }
        public string CountrySearch { get; set; }
        public string SelectedType { get; set; }
        public string GuestsSearch { get; set; }
        public string DaysSearch { get; set; }

        public ICommand SearchCommand { get; }

        public GuestView(User user)
        {
            InitializeComponent();
            _user = user;
            UsernameTextBlock.Text = $"{_user.Username}";

            SearchCommand = new RelayCommand<object>(_ => OpenSearchResults());

            LoadFavoriteAccommodations();
        }

        private void OpenSearchResults()
        {
            var parameters = new SearchParameters
            {
                Name = NameSearch?.ToLower() ?? "",
                City = CitySearch?.ToLower() ?? "",
                Country = CitySearch?.ToLower() ?? "",
                Type = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString().ToLower(),
                Guests = int.TryParse(GuestsSearch, out int g) ? g : 0,
                Days = int.TryParse(DaysSearch, out int d) ? d : 0
            };

            var searchControl = new DisplaySearchAccommodation(_user, Window.GetWindow(this) as WebHostWindow, parameters);
            (Window.GetWindow(this) as WebHostWindow).NavigateTo(searchControl);
        }

        private void LoadFavoriteAccommodations()
        {
            var accommodations = accommodationRepository.GetAll();

            foreach (var accommodation in accommodations)
            {
                accommodation.Images = imageRepository.GetByAccommodationId(accommodation.Id);
                accommodation.CurrentImageIndex = 0;
            }

            _favoriteAccommodations = new ObservableCollection<Accommodation>(
                accommodations.Where(a => a.IsFavorite)
            );

            DataContext = this;
        }

        private void ScrollLeft_Click(object sender, RoutedEventArgs e)
        {
            FavoritesScrollViewer.ScrollToHorizontalOffset(FavoritesScrollViewer.HorizontalOffset - 250);
        }

        private void ScrollRight_Click(object sender, RoutedEventArgs e)
        {
            FavoritesScrollViewer.ScrollToHorizontalOffset(FavoritesScrollViewer.HorizontalOffset + 250);
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.ToLower();
            string city = CityTextBox.Text.ToLower();
            string country = CountryTextBox.Text.ToLower();
            string type = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString().ToLower();
            int.TryParse(GuestsTextBox.Text, out int guests);
            int.TryParse(DaysTextBox.Text, out int days);

            var searchParams = new SearchParameters
            {
                Name = name,
                City = city,
                Country = country,
                Type = type,
                Guests = guests,
                Days = days
            };

            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                var displaySearch = new DisplaySearchAccommodation(_user, hostWindow, searchParams);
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
            NameTextBox.Text = "";
            CityTextBox.Text = "";
            CountryTextBox.Text = "";
            GuestsTextBox.Text = "";
            DaysTextBox.Text = "";
            TypeComboBox.SelectedIndex = -1;
        }


    }
}
