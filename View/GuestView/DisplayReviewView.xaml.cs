using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Service.GuestService.Helper;
using BookingApp.ViewModels.GuestViewModel;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class DisplayReviewView : UserControl
    {
        private DisplayReviewViewModel _viewModel;
        private UserDTO _user;
        private WebHostWindow _hostWindow;
        public DisplayReviewView(UserDTO user, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _viewModel = new DisplayReviewViewModel(user.ToUser());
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
        private void Close_Click(object sender, RoutedEventArgs e) => Window.GetWindow(this)?.Close();
        private void LeaveReview_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button
                && button.DataContext is GuestReviewDTO review
                && Window.GetWindow(this) is WebHostWindow hostWindow)
            {
                var leaveReviewView = new LeaveReviewView(_user, review.Reservation.Id, hostWindow);
                hostWindow.NavigateTo(leaveReviewView);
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
        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowAll();
        }

        private void ShowPending_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowPending();
        }

        private void ShowCompleted_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowCompleted();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowAll();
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

    }
}
