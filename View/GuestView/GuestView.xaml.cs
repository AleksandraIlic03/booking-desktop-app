using BookingApp.Model;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Utill;
using BookingApp.Model.OwnerModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Service.OwnerService;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Service.GuestService.Helper;
using BookingApp.Repository.GuestRepository;
using BookingApp.Service.GuestService;
using BookingApp.ViewModels.GuestViewModel;
using System;

namespace BookingApp.View
{
    public partial class GuestView : UserControl, INotifyPropertyChanged
    {
        private readonly User _user;
        private readonly WebHostWindow _hostWindow;
        private readonly GuestViewModel _viewModel;

        private SearchParametersDTO _searchParameters;
        public SearchParametersDTO SearchParameters
        {
            get => _searchParameters;
            set
            {
                _searchParameters = value;
                OnPropertyChanged(nameof(SearchParameters));
            }
        }

        public GuestView(User user, WebHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            UsernameTextBlock.Text = $"{_user.Username}";

            _viewModel = new GuestViewModel(user, hostWindow);
            DataContext = _viewModel;
            if (_viewModel != null)
            {
                _viewModel.ScrollLeft += () => FavoritesScrollViewer.ScrollToHorizontalOffset(FavoritesScrollViewer.HorizontalOffset - 280);
                _viewModel.ScrollRight += () => FavoritesScrollViewer.ScrollToHorizontalOffset(FavoritesScrollViewer.HorizontalOffset + 280); 
            }

            SearchParameters = new SearchParametersDTO();
            
            SearchParameters.AdvanceSearch = false;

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

        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is GuestViewModel viewModel)
            {
                if (SearchPanel1.Visibility == Visibility.Visible)
                {
                    viewModel.SearchParameters.AdvanceSearch = true;
                    SearchPanel1.Visibility = Visibility.Collapsed;
                    SearchPanel2.Visibility = Visibility.Visible;
                }
                else
                {
                    viewModel.SearchParameters.AdvanceSearch = false;
                    SearchPanel1.Visibility = Visibility.Visible;
                    SearchPanel2.Visibility = Visibility.Collapsed;
                }
            }
        }

        
        private void OpenForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayForumsView(_user, host));
        }
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchParameters = new SearchParametersDTO();
        }
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is GuestViewModel viewModel)
            {
                NavigationHelper.Navigate(this, host => new DisplaySearchAccommodation(_user, host, viewModel.SearchParameters));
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
