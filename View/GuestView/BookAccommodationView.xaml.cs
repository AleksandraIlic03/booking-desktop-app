using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Service.GuestService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class BookAccommodationView : UserControl
    {
        private Accommodation _selectedAccommodation;
        private ReservationService reservationService;

        private readonly User _user;
        private readonly WebHostWindow _hostWindow;

        private SearchParameters _lastSearchParameters;

        private DateTime _selectedStartDate;
        private int _selectedNights;


        public BookAccommodationView(Accommodation accommodation, User user, WebHostWindow hostWindow, SearchParameters parameters)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;

            this.DataContext = accommodation;

            _selectedAccommodation = accommodation;
            reservationService = new ReservationService();
            _lastSearchParameters = parameters;

            StartDatePicker.SelectedDate = DateTime.Today;
            EndDatePicker.SelectedDate = DateTime.Today.AddDays(30);

            UsernameTextBlock.Text = $"{_user.Username}";

            FillSearchUIFromParameters(parameters);
        }

        private SearchParameters GetSearchParametersFromUI()
        {
            int.TryParse(GuestsTextBox.Text, out int guests);
            int.TryParse(DaysTextBox.Text, out int days);

            string type = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            return new SearchParameters
            {
                Name = NameTextBox.Text,
                City = CityTextBox.Text,
                Country = CountryTextBox.Text,
                Type = type,
                Guests = guests,
                Days = days
            };
        }

        private void FillSearchUIFromParameters(SearchParameters parameters)
        {
            NameTextBox.Text = parameters.Name;
            CityTextBox.Text = parameters.City;
            CountryTextBox.Text = parameters.Country;
            GuestsTextBox.Text = parameters.Guests.ToString();
            DaysTextBox.Text = parameters.Days.ToString();

            if (!string.IsNullOrEmpty(parameters.Type))
            {
                var match = TypeComboBox.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Content.ToString().Equals(parameters.Type, StringComparison.OrdinalIgnoreCase));
                if (match != null) TypeComboBox.SelectedItem = match;
            }
        }


        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var searchParams = GetSearchParametersFromUI();

            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                var displaySearch = new DisplaySearchAccommodation(_user, hostWindow, searchParams);
                hostWindow.NavigateTo(displaySearch);
            }
        }

        private void CheckDates_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateDates(out DateTime startDate, out DateTime endDate, out int nights)) return;

            AvailableRangesTextBlock.Text = $"Available date ranges for a {nights}-day stay:";


            var availableDates = reservationService.FindAvailableStartDates(
                _selectedAccommodation, startDate, endDate, nights);

            while (availableDates.Count == 0)
            {
                endDate = endDate.AddDays(30);

                availableDates = reservationService.FindAvailableStartDates(
                _selectedAccommodation, startDate, endDate, nights);
            }

            ShowAvailableDates(availableDates, nights);
        }

        private bool ValidateDates(out DateTime startDate, out DateTime endDate, out int nights)
        {
            startDate = StartDatePicker.SelectedDate ?? DateTime.MinValue;
            endDate = EndDatePicker.SelectedDate ?? DateTime.MinValue;
            nights = int.TryParse(NightsTextBox.Text, out int n) ? n : -1;

            HideMessages();

            if (startDate == DateTime.MinValue || endDate == DateTime.MinValue)
            {
                ShowError("Please select both start and end date.");
                return false;
            }

            if (nights <= 0)
            {
                ShowError("Please enter a valid number of nights.");
                return false;
            }

            if (startDate < DateTime.Today || endDate < DateTime.Today)
            {
                ShowError("Date can't be in the past.");
                return false;
            }

            if (startDate >= endDate)
            {
                ShowError("Start date must be before end date.");
                return false;
            }

            if (nights < _selectedAccommodation.MinReservationDays)
            {
                ShowError($"Minimum stay is {_selectedAccommodation.MinReservationDays} nights.");
                return false;
            }

            if (nights > (endDate - startDate).Days)
            {
                ShowError($"Number of nights ({nights}) can't exceed selected date range.");
                return false;
            }

            return true;
        }

        private void ShowAvailableDates(List<DateTime> dates, int numberOfNights)
        {
            HideMessages();
            DatesPanel.Children.Clear();

            foreach (var date in dates)
            {
                Button availablePeriod = new Button
                {
                    Content = $"{date:MMM dd} – {date.AddDays(numberOfNights):MMM dd}",
                    Tag = (date, numberOfNights),
                    Margin = new Thickness(5),
                    Padding = new Thickness(10)
                };

                availablePeriod.Click += Reserve_Click;
                DatesPanel.Children.Add(availablePeriod);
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

        private void Reserve_Click(object sender, RoutedEventArgs e)
        {
            HideMessages();

            var availablePeriod = sender as Button;
            var (startDate, nights) = ((DateTime, int))availablePeriod.Tag;

            _selectedStartDate = startDate;
            _selectedNights = nights;

            DatesPanel.Children.Clear();
            DatesPanel.Children.Add(availablePeriod);

            availablePeriod.IsEnabled = false;

            StartDatePicker.SelectedDate = startDate;
            EndDatePicker.SelectedDate = startDate.AddDays(nights);

            ReservationSection.Visibility = Visibility.Visible; // sekcija gde se unose gosti
        }


        private bool ValidateGuestInput(out int numberOfGuests)
        {
            numberOfGuests = 0;
            HideMessages();

            if (!int.TryParse(ReservationGuestsTextBox.Text, out numberOfGuests))
            {
                ShowError("Please enter a valid number of guests.");
                return false;
            }

            if (numberOfGuests > _selectedAccommodation.MaxGuests)
            {
                ShowError($"Maximum allowed guests is {_selectedAccommodation.MaxGuests}");
                return false;
            }

            if (numberOfGuests == 0)
            {
                ShowError("Minimun allowed guests is 1");
                return false;
            }

            return true;
        }

        private void ConfirmReservation_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateGuestInput(out int numberOfGuests))
                return;

            int guestId = _user.Id;

            bool success = reservationService.MakeReservation(
                guestId,
                _selectedAccommodation,
                _selectedStartDate,
                _selectedNights,
                numberOfGuests);

            if (success)
                ShowSuccess("Reservation successful!");
            else
                ShowError("Failed to reserve. Check availability or guest count.");
        }


        private void ShowError(string message)
        {
            ErrorMessageTextBlock.Text = message;
            ErrorMessageTextBlock.Visibility = Visibility.Visible;
            SuccessMessageTextBlock.Visibility = Visibility.Collapsed;
        }

        private void ShowSuccess(string message)
        {
            SuccessMessageTextBlock.Text = message;
            SuccessMessageTextBlock.Visibility = Visibility.Visible;
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;
        }

        private void HideMessages()
        {
            SuccessMessageTextBlock.Visibility = Visibility.Collapsed;
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;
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

            StartDatePicker.SelectedDate = DateTime.Today;
            EndDatePicker.SelectedDate = DateTime.Today.AddDays(30);
            NightsTextBox.Text = "";
            ReservationGuestsTextBox.Text = "";
            ReservationSection.Visibility = Visibility.Collapsed;
            DatesPanel.Children.Clear();
            HideMessages();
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

        private void PreviousImages_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedAccommodation.CurrentImageIndex > 0)
                _selectedAccommodation.CurrentImageIndex--;
        }

        private void NextImages_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedAccommodation.CurrentImageIndex + 3 < _selectedAccommodation.Images.Count)
                _selectedAccommodation.CurrentImageIndex++;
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


    }
}
