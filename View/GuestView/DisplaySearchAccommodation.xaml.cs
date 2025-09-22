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
using BookingApp.Service.GuestService.Helper;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Service.OwnerService;
using System.Diagnostics.Eventing.Reader;
using Microsoft.VisualBasic.ApplicationServices;

namespace BookingApp.View
{
    public partial class DisplaySearchAccommodation : UserControl, INotifyPropertyChanged
    {
        private readonly Model.User _user;
        private readonly WebHostWindow _hostWindow;
        private SearchParametersDTO _lastSearchParameters;
        public SearchParametersDTO LastSearchParameters
        {
            get => _lastSearchParameters;
            set
            {
                _lastSearchParameters = value;
                OnPropertyChanged(nameof(LastSearchParameters));
            }
        }
        public DisplaySearchAccommodation(Model.User user, WebHostWindow hostWindow, SearchParametersDTO parameters)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            UsernameTextBlock.Text = $"{_user.Username}";
            LastSearchParameters = parameters;
            if(LastSearchParameters.AdvanceSearch)
                DataContext = new SearchAnytimeAnywhereViewModel(parameters, user);
            else
                DataContext = new DisplaySearchAccommodationViewModel(parameters, user);
            ToggleButton_Click();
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
        private void SeeAvailability_Click(object sender, RoutedEventArgs e)
        {
            AccommodationService accommodationService = new AccommodationService();
            Button button = sender as Button;
            if (button != null && button.Tag is AccommodationDTOGuest selectedAccommodation)
            {
                var hostWindow = Window.GetWindow(this) as WebHostWindow;
                if (hostWindow != null)
                {
                    var acc = accommodationService.GetById(selectedAccommodation.Id);
                    accommodationService.LoadImages(acc);

                    if (LastSearchParameters.AdvanceSearch)
                    {
                        var displaySearch = new BookAnytimAnywhere(acc, _user, hostWindow, false, LastSearchParameters);
                        hostWindow.NavigateTo(displaySearch);
                    }
                    else
                    {
                        var displaySearch = new BookAccommodationView(acc, _user, hostWindow, false, LastSearchParameters);
                        hostWindow.NavigateTo(displaySearch);
                    }
                }
            }
        }
        private void OpenForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayForumsView(_user, host));
        }
        private void ChangeSearch_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is DisplaySearchAccommodationViewModel viewModel)
            {
                viewModel.LastSearchParameters.AdvanceSearch = true;
                SearchPanel1.Visibility = Visibility.Collapsed;
                SearchPanel2.Visibility = Visibility.Visible;
                DataContext = new SearchAnytimeAnywhereViewModel(LastSearchParameters, _user);

            }
            else if (this.DataContext is SearchAnytimeAnywhereViewModel viewModel2)
            {
                DataContext = new DisplaySearchAccommodationViewModel(LastSearchParameters, _user);
                viewModel2.LastSearchParameters.AdvanceSearch = false;
                SearchPanel1.Visibility = Visibility.Visible;
                SearchPanel2.Visibility = Visibility.Collapsed;
            }
        }
        private void ToggleButton_Click()
        {
            if (LastSearchParameters.AdvanceSearch)
            {
                SearchPanel1.Visibility = Visibility.Collapsed;
                SearchPanel2.Visibility = Visibility.Visible;
            }
            else
            { 
                SearchPanel1.Visibility = Visibility.Visible;
                SearchPanel2.Visibility = Visibility.Collapsed;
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
        private void Close_Click(object sender, RoutedEventArgs e) => Window.GetWindow(this)?.Close();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
