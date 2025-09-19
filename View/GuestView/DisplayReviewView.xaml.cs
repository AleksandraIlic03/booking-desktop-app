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

        private User _user;
        private WebHostWindow _hostWindow;
        public DisplayReviewView(User user, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _viewModel = new DisplayReviewViewModel(user);

            _user = user;
            _hostWindow = hostWindow;
            UsernameTextBlock.Text = $"{_user.Username}";

            DataContext = _viewModel;

        }
        private void Close_Click(object sender, RoutedEventArgs e) => Window.GetWindow(this)?.Close();

        private void LeaveReview_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            var review = button.DataContext as GuestReviewDTO;
            if (review == null) return;

            var hostWindow = Window.GetWindow(this) as WebHostWindow;
            if (hostWindow != null)
            {
                // prosleđuje se Id rezervacije
                var leaveReviewView = new LeaveReviewView(_user, review.Reservation.Id, hostWindow);
                hostWindow.NavigateTo(leaveReviewView);
            }
        }
        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowAll();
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
