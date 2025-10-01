using BookingApp.Model;
using BookingApp.ViewModels;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Service.GuestService.Helper;
using BookingApp.ViewModels.GuestViewModel;
using BookingApp.DTO.GuestDTO;
using Microsoft.Xaml.Behaviors.Core;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class DisplayMyForumView : UserControl
    {
        private DisplayForumsViewModel _viewModel;
        private readonly WebHostWindow _hostWindow;
        private User _user;
        public DisplayMyForumView(User user, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;
            _viewModel = new DisplayForumsViewModel(_user);
            UsernameTextBlock.Text = $"{_user.Username}";

            DataContext = _viewModel;

        }
        private void OpenForums_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayForumsView(_user, host));
        }

        private void ForumItemButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is Button closeButton && closeButton.Content.ToString() == "Close")
            {
                e.Handled = true;
            }
        }

        private void CloseOpenButton_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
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
        private void OpenForum_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;

            if (button != null)
            {
                var forum = button.DataContext as ForumDTO;

                if (forum != null)
                {
                    NavigationHelper.Navigate(this, host => new OpenForumView(_user, forum.Id, host));
                }
            }
        }
        private void CreateForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new CreateForumView(_user, host));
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
        
    }
}
