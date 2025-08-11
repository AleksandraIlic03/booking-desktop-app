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

        public DisplaySearchAccommodation(User user, WebHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;

            LoadAccommodations();
        }

        public DisplaySearchAccommodation(User user, WebHostWindow hostWindow, SearchParameters parameters)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            UsernameTextBlock.Text = $"{_user.Username}";

            LoadAccommodations();

            _lastSearchParameters = parameters;

            FillFromPreviousSearch(parameters);
            RunPreviousSearch(parameters);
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

            var filtered = _accommodations.Where(a =>
                (string.IsNullOrEmpty(name) || a.Name.ToLower().Contains(name)) &&
                (string.IsNullOrEmpty(city) || a.Location.City.ToLower().Contains(city)) &&
                (string.IsNullOrEmpty(country) || a.Location.Country.ToLower().Contains(country)) &&
                (string.IsNullOrEmpty(type) || (a.Type != null && a.Type.Name.ToLower() == type)) &&
                (guests == 0 || guests <= a.MaxGuests) &&
                (days == 0 || days >= a.MinReservationDays)
            ).ToList();

            _filteredAccommodations.Clear();
            foreach (var acc in filtered)
                _filteredAccommodations.Add(acc);

            AccommodationItemsControl.ItemsSource = _filteredAccommodations;


        }

        private void RunPreviousSearch(SearchParameters parameters)
        {
            var filtered = _accommodations.Where(a =>
                (string.IsNullOrEmpty(parameters.Name) || a.Name.ToLower().Contains(parameters.Name)) &&
                (string.IsNullOrEmpty(parameters.City) || (a.Location != null && a.Location.City != null && a.Location.City.ToLower().Contains(parameters.City))) &&
                (string.IsNullOrEmpty(parameters.Country) || (a.Location != null && a.Location.Country != null && a.Location.Country.ToLower().Contains(parameters.Country))) &&
                (string.IsNullOrEmpty(parameters.Type) || (a.Type != null && a.Type.Name.ToLower() == parameters.Type)) &&
                (parameters.Guests == 0 || parameters.Guests <= a.MaxGuests) &&
                (parameters.Days == 0 || parameters.Days >= a.MinReservationDays)
            ).ToList();


            _filteredAccommodations.Clear();
            foreach (var acc in filtered)
                _filteredAccommodations.Add(acc);

            AccommodationItemsControl.ItemsSource = _filteredAccommodations;
        }

        private void FillFromPreviousSearch(SearchParameters parameters)
        {
            NameTextBox.Text = parameters.Name;
            CityTextBox.Text = parameters.City;
            CountryTextBox.Text = parameters.Country;
            GuestsTextBox.Text = parameters.Guests.ToString();
            DaysTextBox.Text = parameters.Days.ToString();

            if (!string.IsNullOrEmpty(parameters.Type))
            {
                foreach (ComboBoxItem item in TypeComboBox.Items)
                {
                    if (item.Content.ToString().ToLower() == parameters.Type)
                    {
                        TypeComboBox.SelectedItem = item;
                        break;
                    }
                }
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


        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void Home_Click(object sender, MouseButtonEventArgs e)
        {
            _hostWindow.MainContent.Content = new GuestView(_user);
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
