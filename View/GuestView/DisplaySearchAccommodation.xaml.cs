using System.Windows;
using System.Windows.Controls;
using BookingApp.DTO.GuestDTO;
using BookingApp.ViewModels.GuestViewModel;
using BookingApp.Service.GuestService.Helper;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Service.OwnerService;
using BookingApp.Model;

namespace BookingApp.View
{
    public partial class DisplaySearchAccommodation : UserControl, INotifyPropertyChanged
    {
        private UserDTO _user;
        private WebHostWindow _hostWindow;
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
        public DisplaySearchAccommodation(UserDTO user, WebHostWindow hostWindow, SearchParametersDTO parameters)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            UsernameTextBlock.Text = $"{_user.Username}";
            LastSearchParameters = parameters;
            if(LastSearchParameters.AdvanceSearch)
                DataContext = new SearchAnytimeAnywhereViewModel(parameters, user.ToUser());
            else
                DataContext = new DisplaySearchAccommodationViewModel(parameters, user.ToUser());
            ToggleButton_Click();
        }
        private void SeeAvailability_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button
                && button.Tag is AccommodationDTOGuest selectedAccommodation
                && Window.GetWindow(this) is WebHostWindow hostWindow)
            {
                var accommodationService = new AccommodationService();
                var acc = accommodationService.GetById(selectedAccommodation.Id);
                accommodationService.LoadImages(acc);

                UserControl displaySearch = LastSearchParameters.AdvanceSearch
                    ? new BookAnytimAnywhere(acc, _user, hostWindow, false, LastSearchParameters)
                    : new BookAccommodationView(acc, _user, hostWindow, false, LastSearchParameters);

                hostWindow.NavigateTo(displaySearch);
            }
        }

        private void OpenMyForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayMyForumView(_user, host));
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
                DataContext = new SearchAnytimeAnywhereViewModel(LastSearchParameters, _user.ToUser());

            }
            else if (this.DataContext is SearchAnytimeAnywhereViewModel viewModel2)
            {
                DataContext = new DisplaySearchAccommodationViewModel(LastSearchParameters, _user.ToUser());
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
