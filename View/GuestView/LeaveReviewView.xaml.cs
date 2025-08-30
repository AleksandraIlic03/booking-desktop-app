using BookingApp.Model;
using BookingApp.ViewModels;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Service.GuestService.Helper;

namespace BookingApp.View
{
    public partial class LeaveReviewView : UserControl
    {
        private LeaveReviewViewModel _viewModel;
        private User _user;
        public LeaveReviewView(User user, int accomodationId, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _user = user;
            _viewModel = new LeaveReviewViewModel(_user, accomodationId);
            UsernameTextBlock.Text = $"{_user.Username}";

            DataContext = _viewModel;

        }
        private void Home_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new GuestView(_user, host));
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
        private void YourReservations_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayReservationsView(_user, host));
        }
        private void Reviews_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayReviewView(_user, host));
        }
        private void Close_Click(object sender, RoutedEventArgs e) => Window.GetWindow(this)?.Close();
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ResetForm();
        }
    }
}
