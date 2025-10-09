using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Service.GuestService.Helper;
using BookingApp.ViewModels.GuestViewModel;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class DisplayReservationsView : UserControl
    {
        private DisplayReservationsViewModel _viewModel;
        private WebHostWindow _hostWindow;

        private UserDTO _user;

        public DisplayReservationsView(UserDTO user, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _viewModel = new DisplayReservationsViewModel(user.ToUser());

            _user = user;
            _hostWindow = hostWindow;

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
        private void Close_Click(object sender, RoutedEventArgs e) => Window.GetWindow(this)?.Close();

        private void ChangeDates_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button
                && button.DataContext is AccommodationReservationDTO reservation
                && Window.GetWindow(this) is WebHostWindow hostWindow)
            {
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
