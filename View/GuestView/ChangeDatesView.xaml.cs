using BookingApp.Model;
using BookingApp.Service.GuestService.Helper;
using BookingApp.ViewModels.GuestViewModel;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class ChangeDatesView : UserControl
    {
        private ChangeDatesViewModel _viewModel;
        private WebHostWindow _hostWindow;
        private UserDTO _user;
        public ChangeDatesView(UserDTO user, WebHostWindow hostWindow, int reservationId)
        {
            InitializeComponent();

            _viewModel = new ChangeDatesViewModel(user.ToUser(), reservationId);
            _hostWindow = hostWindow;
            _user = user;

            _viewModel.NavigateToReservations = () =>
            {
                hostWindow.NavigateTo(new DisplayRequestsView(user, hostWindow));
            };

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
        private void OpenForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayForumsView(_user, host));
        }

        private void OpenMyForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayMyForumView(_user, host));
        }
        private void GoForward_Click(object sender, RoutedEventArgs e)
        {
            if (_hostWindow != null)
            {
                _hostWindow.GoForward();
            }
        }
        private void Close_Click(object sender, RoutedEventArgs e) => Window.GetWindow(this)?.Close();
        private void Reviews_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayReviewView(_user, host));
        }
        private void Home_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new GuestView(_user, host));
        }
        private void YourReservations_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayReservationsView(_user, host));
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
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ResetForm();
        }
    }
}
