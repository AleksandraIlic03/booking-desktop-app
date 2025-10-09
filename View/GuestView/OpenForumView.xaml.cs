using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Service.GuestService.Helper;
using BookingApp.ViewModels.GuestViewModel;
using System.Collections.Specialized;
using System.Windows.Threading;
using System;

namespace BookingApp.View
{
    public partial class OpenForumView : UserControl
    {
        private OpenForumViewModel _viewModel;

        private WebHostWindow _hostWindow;
        private UserDTO _user;
        public OpenForumView(UserDTO user, int forumId, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;
            _viewModel = new OpenForumViewModel(_user.ToUser(), forumId);
            UsernameTextBlock.Text = $"{_user.Username}";

            DataContext = _viewModel;
            ((INotifyCollectionChanged)_viewModel.CurrentForum.Comments).CollectionChanged += Comments_CollectionChanged;

        }
        private void OpenForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayForumsView(_user, host));
        }
        private void Comments_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                this.Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
                {
                    CommentsScrollViewer.ScrollToEnd();
                }));
            }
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
        private void OpenMyForum_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.Navigate(this, host => new DisplayMyForumView(_user, host));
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
