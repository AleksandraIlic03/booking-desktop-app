using BookingApp.DTO.GuestDTO;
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
        private AccommodationDTOGuest _selectedAccommodation;
        private readonly UserDTO _user;
        private readonly WebHostWindow _hostWindow;
        private readonly SearchParametersDTO LastSearch;

        public BookAccommodationView(Accommodation accommodation, UserDTO user, WebHostWindow hostWindow, bool last, SearchParametersDTO parameters)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            LastSearch = parameters;
            UsernameTextBlock.Text = $"{_user.Username}";

            this.DataContext = new BookAccommodationViewModel(accommodation, user.ToUser(), last);
            _selectedAccommodation = AccommodationDTOGuest.FromModel(accommodation);
        }
        private void OpenForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayForumsView(_user, host));
        }
        private void OpenMyForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayMyForumView(_user, host));
        }
        private void LastSearch_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplaySearchAccommodation(_user, host, LastSearch));
        }
        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            if (_hostWindow != null)
            {
                _hostWindow.GoBack();
            }
        }

        private void GoForward_Click(object sender, RoutedEventArgs e)
        {
            if (_hostWindow != null)
            {
                _hostWindow.GoForward();
            }
        }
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
