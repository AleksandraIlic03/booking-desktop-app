using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels.OwnerViewModels;

namespace BookingApp.View
{
    public partial class HelpView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        public List<string> Topics { get; set; }
        private NotificationBellService _notificationBellService;
        private readonly ReportsViewModel _reportsViewModel;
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

        private void RenderHelpContent(string topic)
        {
            HelpContentPanel.Children.Clear();

           
            string icon = HelpContentProvider.GetTopicIcon(topic);
            AddTextBlock($"{icon} {topic}", 20, true); 

            string contentText = HelpContentProvider.GetHelpText(topic);
            AddTextBlock(contentText, 14); 
        }

        private void AddTextBlock(string text, double fontSize, bool isBold = false)
        {
            HelpContentPanel.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = fontSize,
                FontWeight = isBold ? FontWeights.Bold : FontWeights.Normal,
                Foreground = isBold ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#659BB9")) : Brushes.Black,
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            });
        }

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

        private void UserPanel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Otvorene korisničke opcije.");
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

        private void AccommodationButton_Click(object sender, RoutedEventArgs e) =>
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);

        private void HomeButton_Click(object sender, RoutedEventArgs e) =>
            _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);

        private void ForumButton_Click(object sender, RoutedEventArgs e) =>
          _hostWindow.MainContent.Content = new ForumView(_user, _hostWindow);

        private void Suggestion_Click(object sender, RoutedEventArgs e) =>
         _hostWindow.MainContent.Content = new SuggestionsWindow(_user, _hostWindow);

        
        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Visible;
            var animation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = -280,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                AccelerationRatio = 0.3
            };
            (SidebarMenu.RenderTransform as TranslateTransform)?.BeginAnimation(TranslateTransform.XProperty, animation);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.NavigateTo(new RegisterAccommodationView(_user, _hostWindow, typeof(OwnerView)));
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.NavigateTo(new HelpView(_user, _hostWindow));
        }

        private void RequestsButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
        }

        private void RateGuestsButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.NavigateTo(new GuestRatingView(_user, _hostWindow));
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => SidebarMenu.Visibility = Visibility.Collapsed;

        private void SuggestionsButton_Click(object sender, RoutedEventArgs e) { }
        private void GeneratePdfButton_Click(object sender, RoutedEventArgs e) { }

        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {

            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }

        private void UpdateNotificationBadge(int count)
        {
            if (count > 0)
            {
                NotificationBadge.Visibility = Visibility.Visible;
                NotificationCountText.Text = count.ToString();
            }
            else
            {
                NotificationBadge.Visibility = Visibility.Collapsed;
            }
        }

        private void NavigationButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.NavigateTo(new OwnerView(_user, _hostWindow));
        }

    }
}
