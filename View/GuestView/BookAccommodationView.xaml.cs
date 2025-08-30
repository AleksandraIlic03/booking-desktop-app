using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Service.GuestService;
using BookingApp.Service.GuestService.Helper;
using BookingApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class BookAccommodationView : UserControl
    {
        private Accommodation _selectedAccommodation;
        private readonly User _user;
        private readonly WebHostWindow _hostWindow;

        public BookAccommodationView(Accommodation accommodation, User user, WebHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;

            this.DataContext = new BookAccommodationViewModel(accommodation, user);
            _selectedAccommodation = accommodation;
        }
        private void NavigateTo(UserControl view) =>
            (Window.GetWindow(this) as WebHostWindow)?.NavigateTo(view);
        private void Close_Click(object sender, RoutedEventArgs e) => Window.GetWindow(this)?.Close();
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
            NavigationHelper.Navigate(this, host => new GuestView(_user, host));
        }
    }
}
