using BookingApp.DTO;
using BookingApp.Model;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using BookingApp.ViewModels;
using System.Windows.Input;
using System.Windows.Media;
using BookingApp.DTO.GuestDTO;
namespace BookingApp.View
{
    public partial class ForumPageView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        private readonly ReportsViewModel _reportsViewModel;
        private readonly SidebarService _sidebarService;
        private readonly NavigationService _navigationService;
        private readonly Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationBellService;
        public ForumPageViewModel ViewModel { get; private set; }
        public ForumPageView(User user, MobileHostWindow hostWindow, int locationId)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            ViewModel = new ForumPageViewModel(locationId, _user);
            this.DataContext = ViewModel;
            _reportsViewModel = new ReportsViewModel(_user);
            _sidebarService = new SidebarService(SidebarMenu);
            _navigationService = new NavigationService(_user, _hostWindow);
            _navigationMap = new Dictionary<string, Action>
            {
                { "Back", () => _navigationService.NavigateToOwnerView() },
                { "Home", () => _navigationService.NavigateToOwnerView() },
                { "AccommodationView", () => _navigationService.NavigateToAccommodationView() },
                { "Add", () => _navigationService.NavigateToRegisterAccommodationView() },
                { "Help", () => _navigationService.NavigateToHelpView() },
                { "Requests", () => _navigationService.NavigateToRequestsView() },
                { "RateGuests", () => _navigationService.NavigateToGuestRatingView() },
                { "Exit", () => Window.GetWindow(this)?.Close() },
                { "Logout", () => { new SignInForm().Show(); Window.GetWindow(this)?.Close(); } },
                   { "SuggestionsWindow",()=>_navigationService.NavigateToSuggestionView()},
                { "Menu", () => _sidebarService.Show() },
                {"Forum",()=> _navigationService.NavigateToForumView()},
                { "GeneratePdf", () => {} }
            };
            _notificationBellService = new NotificationBellService(_user.Id);
            _notificationBellService.OnTotalCountChanged += count =>
            {
                Dispatcher.Invoke(() =>
                {
                    NotificationCountText.Text = count.ToString();
                    NotificationBadge.Visibility = count > 0 ? Visibility.Visible : Visibility.Collapsed;
                });
            };
            _notificationBellService.Refresh();
        }
        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Komentar uspešno prijavljen!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void CommentGrid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Grid grid && grid.DataContext is CommentDTO comment)
            {
                foreach (var c in ViewModel.GuestComments) c.IsSelected = false;
                foreach (var c in ViewModel.OwnerComments) c.IsSelected = false;

                comment.IsSelected = true;
                if (!comment.IsOwner)
                    ViewModel.SelectGuestComment(comment);

                // Ako je owner komentar, samo postavi IsSelected = true i eventualno ReplyPrefix
                if (comment.IsOwner)
                    ViewModel.ReplyPrefix = $"Odgovor vlasniku {comment.CretorName}: ";
            }
        }


        private void CommentTextBox_GotFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox.Text == "Unesite komentar")
            {
                textBox.Text = string.Empty;
                textBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }
        private void CommentTextBox_LostFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = "Unesite komentar";
                textBox.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }
        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string key && _navigationMap.ContainsKey(key))
                _navigationMap[key].Invoke();
        }
        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {
            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }
        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            _sidebarService.Show();
        }
        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            _sidebarService.Hide();
        }
    }
}