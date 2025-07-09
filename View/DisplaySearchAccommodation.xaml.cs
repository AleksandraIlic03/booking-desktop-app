using BookingApp.Model;
using BookingApp.Repository;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class DisplaySearchAccommodation : UserControl
    {
        private readonly User _guest;
        private readonly WebHostWindow _hostWindow;

        private AccommodationRepository accommodationRepository = new AccommodationRepository();
        private ImageRepository imageRepository = new ImageRepository();

        private ObservableCollection<Accommodation> _accommodations;
        private ObservableCollection<Accommodation> _filteredAccommodations;

        public DisplaySearchAccommodation(User guest, WebHostWindow hostWindow)
        {
            InitializeComponent();
            _guest = guest;
            _hostWindow = hostWindow;

            LoadAccommodations();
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


        private void Close_Click(object sender, MouseButtonEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void Home_Click(object sender, MouseButtonEventArgs e)
        {
            _hostWindow.MainContent.Content = new GuestView(_guest);
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Text = "";
            CityTextBox.Text = "";
            CountryTextBox.Text = "";
            TypeComboBox.SelectedIndex = -1;
            GuestsTextBox.Text = "";
            DaysTextBox.Text = "";

            AccommodationItemsControl.ItemsSource = _accommodations;

        }


    }
}
