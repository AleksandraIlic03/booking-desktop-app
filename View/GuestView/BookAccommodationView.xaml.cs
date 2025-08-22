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

            FillFromLastSearch(parameters);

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

        private void FillFromLastSearch(SearchParameters parameters)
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

        private void CheckDates_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                ShowError("Please select both start and end date.");
                return;
            }

            if (!int.TryParse(NightsTextBox.Text, out int numberOfNights))
            {
                ShowError("Please enter a valid number of nights.");
                return;
            }

            DateTime startDate = StartDatePicker.SelectedDate.Value;
            DateTime endDate = EndDatePicker.SelectedDate.Value;

            if (numberOfNights < _selectedAccommodation.MinReservationDays)
            {
                ShowError($"Minimum stay is {_selectedAccommodation.MinReservationDays} nights.");
                return;
            }

            if (startDate < DateTime.Today || endDate < DateTime.Today)
            {
                ShowError("Date can't be in the past.");
                return;
            }

            if (startDate >= endDate)
            {
                ShowError("Start date must be before end date.");
                return;
            }

            int totalIntervalDays = (endDate - startDate).Days;

            if (numberOfNights > totalIntervalDays)
            {
                ShowError($"Number of nights ({numberOfNights}) can't be greater than the selected date range ({totalIntervalDays} days).");
                return;
            }


            AvailableRangesTextBlock.Text = $"Available date ranges for a {numberOfNights}-day stay:";


            var availableDates = reservationService.FindAvailableStartDates(
                _selectedAccommodation, startDate, endDate, numberOfNights);

            if (availableDates.Count == 0)
            {
                ShowError("No available dates in this range. Try changing the range.");
                return;
            }

            ShowAvailableDates(availableDates, numberOfNights);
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
