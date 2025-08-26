using BookingApp.Model;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System.Windows.Input;
using BookingApp.Model.OwnerModel;
using BookingApp.Model.GuestModel;
using BookingApp.Repository.OwnerRepository;

namespace BookingApp.View
{
    public partial class DisplaySearchAccommodation : UserControl
    {
        private readonly User _user;
        private readonly WebHostWindow _hostWindow;

        private readonly AccommodationRepository accommodationRepository = new AccommodationRepository();
        private readonly ImageRepository imageRepository = new ImageRepository();

        private ObservableCollection<Accommodation> _accommodations;
        private ObservableCollection<Accommodation> _filteredAccommodations;

        private SearchParameters _lastSearchParameters;

        public DisplaySearchAccommodation(User user, WebHostWindow hostWindow, SearchParameters parameters)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            UsernameTextBlock.Text = $"{_user.Username}";

            LoadAccommodations();

            if (parameters != null)
            {
                _lastSearchParameters = parameters;
                FillFromPreviousSearch(parameters);
                ApplySearch(parameters);
            }
        }

        private void LoadAccommodations()
        {
            var accommodations = accommodationRepository.GetAll();

            foreach (var accommodation in accommodations)
            {
                accommodation.Images = imageRepository.GetByAccommodationId(accommodation.Id);
                accommodation.CurrentImageIndex = 0;
            }

            _accommodations = new ObservableCollection<Accommodation>(accommodations);
            _filteredAccommodations = new ObservableCollection<Accommodation>(accommodations);

            AccommodationItemsControl.ItemsSource = _filteredAccommodations;
        }

        private void ApplySearch(SearchParameters parameters)
        {
            string SafeToLower(string s) => s?.ToLower() ?? "";

            var filtered = _accommodations.Where(a =>
            SafeToLower(a.Name).Contains(SafeToLower(parameters.Name)) &&
            SafeToLower(a.Location?.City).Contains(SafeToLower(parameters.City)) &&
            SafeToLower(a.Location?.Country).Contains(SafeToLower(parameters.Country)) &&
            SafeToLower(a.Type?.Name) == SafeToLower(parameters.Type) &&
            (parameters.Guests == 0 || parameters.Guests <= a.MaxGuests) &&
            (parameters.Days == 0 || parameters.Days >= a.MinReservationDays)).ToList();


            _filteredAccommodations.Clear();
            foreach (var acc in filtered)
                _filteredAccommodations.Add(acc);

            AccommodationItemsControl.ItemsSource = _filteredAccommodations;

        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            FilterAccommodations();
        }

        private void FilterAccommodations()
        {
            string name = NameTextBox.Text.ToLower();
            string city = CityTextBox.Text.ToLower();
            string country = CountryTextBox.Text.ToLower();
            string type = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString().ToLower();

            int.TryParse(GuestsTextBox.Text, out int guests);
            int.TryParse(DaysTextBox.Text, out int days);

            _lastSearchParameters = new SearchParameters
            {
                Name = name,
                City = city,
                Country = country,
                Type = type,
                Guests = guests,
                Days = days
            };

            ApplySearch(_lastSearchParameters);
        }

        private void RunPreviousSearch(SearchParameters parameters)
        {
            ApplySearch(parameters);
        }

        private void FillFromPreviousSearch(SearchParameters parameters)
        {
            NameTextBox.Text = parameters.Name;
            CityTextBox.Text = parameters.City;
            CountryTextBox.Text = parameters.Country;
            GuestsTextBox.Text = parameters.Guests.ToString();
            DaysTextBox.Text = parameters.Days.ToString();

            //Popunjavanje ComboBox-a za tip
            if (!string.IsNullOrEmpty(parameters.Type))
            {
                var match = TypeComboBox.Items
                    .Cast<ComboBoxItem>()
                    .FirstOrDefault(item => item.Content.ToString().ToLower() == parameters.Type.ToLower());

                if (match != null) TypeComboBox.SelectedItem = match;
            }

        }


        private void SeeAvailability_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button?.DataContext is Accommodation selectedAccommodation)
            {
                var hostWindow = Window.GetWindow(this) as WebHostWindow;
                if (hostWindow != null)
                {
                    var displaySearch = new BookAccommodationView(selectedAccommodation, _user, hostWindow, _lastSearchParameters);
                    hostWindow.NavigateTo(displaySearch);
                }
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

        private void Reviews_Click(object sender, RoutedEventArgs e)
        {
            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                var displayReviewView = new DisplayReviewView(_user, hostWindow);
                hostWindow.NavigateTo(displayReviewView);
            }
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
            TypeComboBox.SelectedIndex = -1;
            GuestsTextBox.Text = "";
            DaysTextBox.Text = "";

            LoadAccommodations();

        }

    }
}
