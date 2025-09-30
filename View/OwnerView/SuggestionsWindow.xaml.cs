using BookingApp.DTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for SuggestionsWindow.xaml
    /// </summary>
    public partial class SuggestionsWindow : UserControl
    {
        private User _user;
        private MobileHostWindow _hostWindow;
        private AccommodationRepository _accommodationRepository;

        private NotificationBellService _notificationBellService;
        private readonly ReportsViewModel _reportsViewModel;

        private readonly System.Collections.Generic.Dictionary<string, Action> _navigationMap;
        private readonly AccommodationUIService _service;
        private readonly SidebarService _sidebarService;
        public SuggestionsWindow(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;
            _accommodationRepository = new AccommodationRepository();

            _reportsViewModel = new ReportsViewModel(_user);
            this.DataContext = new SuggestionsWindowViewModel();
            _sidebarService = new SidebarService(SidebarMenu);
            _service = new AccommodationUIService(_user, _hostWindow, SidebarMenu);

            _navigationMap = new System.Collections.Generic.Dictionary<string, Action>
            {
                { "Help",()=>_service.Navigation.NavigateToHelpView()},
                { "Requests",()=>_service.Navigation.NavigateToRequestsView()},
                { "RateGuests",()=>_service.Navigation.NavigateToGuestRatingView()},
                { "RegisterAccommodation",()=>_service.Navigation.NavigateToRegisterAccommodationView()},
                { "OwnerView",()=>_service.Navigation.NavigateToOwnerView()},
                { "AccommodationView",()=>_service.Navigation.NavigateToAccommodationView()},
                { "Logout",()=>{ new SignInForm().Show(); Window.GetWindow(this)?.Close(); } },
                { "Exit",()=>Window.GetWindow(this)?.Close()},
                 {"Menu", ()=>_sidebarService.Show()},
                { "Home",()=>_hostWindow.MainContent.Content=new OwnerView(_user,_hostWindow)},
                {"Forum",()=>_service.Navigation.NavigateToForumView() },
                { "Suggestions",()=>{} },
                { "GeneratePdf",()=>{} }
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
            OpenAccommodationTabButton_Click(null, null);
         
        }

        private void OpenAccommodationTabButton_Click(object sender, RoutedEventArgs e)
        {
            OpenAccommodationTabButton.Background = new SolidColorBrush(Color.FromRgb(232, 156, 174));
            OpenAccommodationTabButton.Foreground = Brushes.White;
            CloseAccommodationTabButton.Background = Brushes.Transparent;
            CloseAccommodationTabButton.Foreground = new SolidColorBrush(Color.FromRgb(232, 156, 174));

            OpenTabPanel.Visibility = Visibility.Visible;
            CloseTabPanel.Visibility = Visibility.Collapsed;
        }

        private void CloseAccommodationTabButton_Click(object sender, RoutedEventArgs e)
        {
            CloseAccommodationTabButton.Background = new SolidColorBrush(Color.FromRgb(232, 156, 174));
            CloseAccommodationTabButton.Foreground = Brushes.White;
            OpenAccommodationTabButton.Background = Brushes.Transparent;
            OpenAccommodationTabButton.Foreground = new SolidColorBrush(Color.FromRgb(232, 156, 174));

            CloseTabPanel.Visibility = Visibility.Visible;
            OpenTabPanel.Visibility = Visibility.Collapsed;
        }

        private void OtvoriSmestaj_Click(object sender, RoutedEventArgs e)
        {
            (_hostWindow as MobileHostWindow)?.NavigateTo(new RegisterAccommodationView(_user, _hostWindow,null));
        }

        private void ZatvoriSmestaj_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is LocationSuggestion suggestion)
            {
                MessageBox.Show($"Uspesno ste zatvorili smeštaj: {suggestion.LocationName}", "Informacija", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Show();
        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Hide();
        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string dest && _navigationMap.ContainsKey(dest))
            {
                _navigationMap[dest].Invoke();
            }
        }

        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {
            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }
    }

    
}
