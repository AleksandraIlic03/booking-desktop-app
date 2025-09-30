using BookingApp.Model;
using BookingApp.ViewModels;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Service.GuestService.Helper;
using BookingApp.DTO.GuestDTO;

namespace BookingApp.View
{
    public partial class LeaveReviewView : UserControl
    {
        private LeaveReviewViewModel _viewModel;
        private WebHostWindow _hostWindow;
        private User _user;
        public LeaveReviewView(User user, int accomodationId, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;
            _viewModel = new LeaveReviewViewModel(_user, accomodationId);
            UsernameTextBlock.Text = $"{_user.Username}";

            DataContext = _viewModel;

        }
        private void ScrollViewer_PreviewDragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0 && IsImageFile(files[0]))
                {
                    e.Effects = DragDropEffects.Copy;
                    e.Handled = true;
                    return;
                }
            }
            e.Effects = DragDropEffects.None;
            e.Handled = true;
        }
        private void ScrollViewer_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null)
                {
                    var viewModel = DataContext as LeaveReviewViewModel;

                    foreach (string filePath in files)
                    {
                        if (IsImageFile(filePath))
                        {
                            viewModel?.AddImageFromPath(filePath);
                        }
                    }
                }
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
        private bool IsImageFile(string filePath)
        {
            string extension = System.IO.Path.GetExtension(filePath)?.ToLower();
            return extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".gif" || extension == ".bmp";
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button
                && button.DataContext is GuestReviewDTO selectedReview)
            {
                var leaveReviewView = new LeaveReviewView(_user, selectedReview.Reservation.Id, _hostWindow);
                _hostWindow.NavigateTo(leaveReviewView);
            }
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
