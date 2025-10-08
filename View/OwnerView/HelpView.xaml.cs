using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels.OwnerViewModels;
using BookingApp.Service.OwnerService.OwnerHelper;
namespace BookingApp.View
{
    public partial class HelpView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        public List<string> Topics { get; set; }
        private NotificationBellService _notificationBellService;
        private readonly ReportsViewModel _reportsViewModel;
        private readonly HelpContentService _helpService = new HelpContentService();
        public HelpView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            _reportsViewModel = new ReportsViewModel(_user);
            DataContext = _reportsViewModel;
            Topics = new List<string>
            {
                "Registracija smeštaja",
                "Ocenjivanje gostiju",
                "Upravljanje zahtevima",
                "Statistika smeštaja",
                "Predlozi sistema",
                "Forumi i komentari",
                "Prijave komentara"
            };
            this.DataContext = this;
            TopicsListBox.SelectedIndex = 0;
            RenderHelpContent(Topics[0]);
            ScrollHelpDocumentToTop();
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
        private void RenderHelpContent(string topic) => _helpService.RenderHelpContent(HelpContentPanel, topic);
      
        private void ScrollHelpDocumentToTop() => HelpScrollViewer?.ScrollToTop();
        private void TopicsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TopicsListBox.SelectedItem is ListBoxItem selectedItem &&
                selectedItem.Content is TextBlock textBlock)
            {
                string topic = textBlock.Text;
                RenderHelpContent(topic);
                ScrollHelpDocumentToTop();
            }
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new SignInForm().Show();
            Window.GetWindow(this)?.Close();
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

        private void AccommodationButton_Click(object sender, RoutedEventArgs e) => _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
        private void HomeButton_Click(object sender, RoutedEventArgs e) => _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);
        private void ForumButton_Click(object sender, RoutedEventArgs e) =>_hostWindow.MainContent.Content = new ForumView(_user, _hostWindow);

        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {
            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }
      
        private void NavigationButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.NavigateTo(new OwnerView(_user, _hostWindow));
        }
    }
}
