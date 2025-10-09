using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Service.GuestService.Helper;
using BookingApp.ViewModels.GuestViewModel;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class DisplayRequestsView : UserControl
    {
        private DisplayRequestsViewModel _viewModel;
        private WebHostWindow _hostWindow;
        private UserDTO _user;
        public DisplayRequestsView(UserDTO user, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _viewModel = new DisplayRequestsViewModel(user.ToUser());
            _hostWindow = hostWindow;
            _user = user;
            UsernameTextBlock.Text = $"{_user.Username}";

            DataContext = _viewModel;
        }
        private void OpenForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayForumsView(_user, host));
        }

        private void OpenMyForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayMyForumView(_user, host));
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
        private void Reviews_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayReviewView(_user, host));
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

    }
}
