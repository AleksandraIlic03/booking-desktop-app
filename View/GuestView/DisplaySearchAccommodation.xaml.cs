using BookingApp.Model;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System.Windows.Input;
using BookingApp.Model.OwnerModel;
using BookingApp.Model.GuestModel;
using BookingApp.Repository.OwnerRepository;
using System.Collections.Generic;
using BookingApp.DTO.GuestDTO;
using System;
using BookingApp.ViewModels.GuestViewModel;

namespace BookingApp.View
{
    public partial class DisplaySearchAccommodation : UserControl
    {
        private readonly User _user;
        private readonly WebHostWindow _hostWindow;
        public DisplaySearchAccommodation(User user, WebHostWindow hostWindow, SearchParametersDTO parameters)
        {
            InitializeComponent();
            _user = user;
            UsernameTextBlock.Text = $"{_user.Username}";
            DataContext = new DisplaySearchAccommodationViewModel(parameters, user);
        }
        private void SeeAvailability_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button?.DataContext is Accommodation selectedAccommodation)
            {
                var hostWindow = Window.GetWindow(this) as WebHostWindow;
                if (hostWindow != null)
                {
                    var displaySearch = new BookAccommodationView(selectedAccommodation, _user, hostWindow);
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
    }
}
