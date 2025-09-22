using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.GuestService;
using BookingApp.Service.GuestService.Helper;
using BookingApp.ViewModels;
using BookingApp.ViewModels.GuestViewModel;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;


namespace BookingApp.View
{
    public partial class DisplayReservationsView : UserControl
    {
        private DisplayReservationsViewModel _viewModel;
        private WebHostWindow _hostWindow;

        private User _user;

        public DisplayReservationsView(User user, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _viewModel = new DisplayReservationsViewModel(user);

            _user = user;
            _hostWindow = hostWindow;

            UsernameTextBlock.Text = $"{_user.Username}";

            DataContext = _viewModel;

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
        private void LeaveReview_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            var reservation = button.DataContext as AccommodationReservationDTO;
            if (reservation == null) return;

            NavigationHelper.Navigate(this, host => new LeaveReviewView(_user, reservation.Id, host));

        }
        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowAll();
        }
        private void ShowUpcoming_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowUpcoming();
        }
        private void ShowOngoing_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowOngoing();
        }
        private void ShowPast_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowPast();
        }
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowAll();
        }
        private void Close_Click(object sender, RoutedEventArgs e) => Window.GetWindow(this)?.Close();

        private void ChangeDates_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            var reservation = button.DataContext as AccommodationReservationDTO;
            if (reservation == null) return;

            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                // prosleđuje se Id rezervacije
                var changeDatesView = new ChangeDatesView(_user, hostWindow, reservation.Id);
                hostWindow.NavigateTo(changeDatesView);
            }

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
        private void SeeRequest_Click(object sender, RoutedEventArgs e)
        {
            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                var displayRequestsView = new DisplayRequestsView(_user, hostWindow);
                hostWindow.NavigateTo(displayRequestsView);
            }
        }


    }
}
