using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.GuestService;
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
    public partial class DisplayRequestsView : UserControl
    {
        private DisplayRequestsViewModel _viewModel;

        private User _user;

        public DisplayRequestsView(User user, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _viewModel = new DisplayRequestsViewModel(user, hostWindow);

            _user = user;
            UsernameTextBlock.Text = $"{_user.Username}";

            DataContext = _viewModel;

        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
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

        private void ChangeDates_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            var reservation = button.DataContext as ReservationADTO;
            if (reservation == null) return;

            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                // prosleđuje se Id rezervacije
                var changeDatesView = new ChangeDatesView(_user, hostWindow, reservation.Id);
                hostWindow.NavigateTo(changeDatesView);
            }
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowAll();
        }

        private void ShowApproved_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowApproved();
        }

        private void ShowRejected_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowRejected();
        }

        private void ShowPending_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowPending();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowAll();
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
    }
}
