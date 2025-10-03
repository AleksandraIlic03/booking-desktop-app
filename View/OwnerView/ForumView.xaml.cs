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
using System.Windows.Media;
namespace BookingApp.View
{
    public partial class ForumView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        private readonly ReportsViewModel _reportsViewModel;
        private readonly SidebarService _sidebarService;
        private readonly NavigationService _navigationService;
        private readonly Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationBellService;
        private ObservableCollection<ForumPostDTO> _forumPosts;

        public ForumView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            _reportsViewModel = new ReportsViewModel(_user);
            this.DataContext = new ForumViewModel();
            _sidebarService = new SidebarService(SidebarMenu);
            _navigationService = new NavigationService(_user, _hostWindow);
            _navigationMap = new Dictionary<string, Action>
            {
                { "Back", () => _navigationService.NavigateToOwnerView() },
                { "Home", () => _navigationService.NavigateToOwnerView() },
                { "AccommodationView", () => _navigationService.NavigateToAccommodationView() },
                { "Add", () => _navigationService.NavigateToRegisterAccommodationView() },
                { "Help", () => _navigationService.NavigateToHelpView() },
                  { "OwnerView",()=>_navigationService.NavigateToOwnerView() },
                { "Requests", () => _navigationService.NavigateToRequestsView() },
                { "RateGuests", () => _navigationService.NavigateToGuestRatingView() },
                   { "SuggestionsWindow",()=>_navigationService.NavigateToSuggestionView()},
                { "Exit", () => Window.GetWindow(this)?.Close() },
                { "Logout", () => { new SignInForm().Show(); Window.GetWindow(this)?.Close(); } },
                { "Menu", () => _sidebarService.Show() },
                { "GeneratePdf", () => {} },
                   {"Forum", ()=>_hostWindow.NavigateTo(new ForumView(_user, _hostWindow))}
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
            LoadForumPosts();
        }

        private void LoadForumPosts()
        {
            _forumPosts = new ObservableCollection<ForumPostDTO>();
            _forumPosts.Add(new ForumPostDTO { Author = "Admin", Message = "Dobrodošli na forum!", Date = DateTime.Now });

        }
        private void OpenForumButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is ForumPostItemViewModel selectedForum)
            {
                (_hostWindow as MobileHostWindow)?.NavigateTo(
                    new ForumPageView(_user, _hostWindow, selectedForum.ForumId)
                );
            }
        }


        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text == "Unesite lokaciju")
            {
                SearchBox.Text = "";
                SearchBox.Foreground = Brushes.Black;
            }
        }
        private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                SearchBox.Text = "Unesite lokaciju";
                SearchBox.Foreground = Brushes.Gray;
            }
        }
        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (DataContext is ForumViewModel vm)
            {
                string text = SearchBox.Text;
                if (text == "Unesite lokaciju")
                    text = "";
                vm.FilterByLocation(text);
            }
        }
        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string key && _navigationMap.ContainsKey(key)) _navigationMap[key].Invoke();
        }
        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            _sidebarService.Show();
        }
        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            _sidebarService.Hide();
        }
        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {
            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }
        private void SendForumMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            var newPost = new ForumPostDTO
            {
                Author = _user.Username,
                Message = message,
                Date = DateTime.Now
            };

            _forumPosts.Add(newPost);

        }
    }
    public class ForumPostDTO
    {
        public string Author { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
    }
}