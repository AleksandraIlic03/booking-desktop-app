using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BookingApp.View
{
    public partial class RescheduleRequestsView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        private readonly RescheduleRequestsViewModel _viewModel;
        private readonly SidebarService _sidebarService;
        private readonly NavigationService _navigationService;
        private readonly Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationServiceBell;
        private readonly ReportsViewModel _reportsViewModel;
        public RescheduleRequestsView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;
            _reportsViewModel = new ReportsViewModel(_user);
            DataContext = _reportsViewModel;
            _viewModel = new RescheduleRequestsViewModel();
            DataContext = _viewModel;

            _sidebarService = new SidebarService(SidebarMenu);
            _navigationService = new NavigationService(_user, _hostWindow);

            _navigationMap = new Dictionary<string, Action>
            {
                {"Back", ()=> _navigationService.NavigateToOwnerView() },
                {"Home", ()=> _navigationService.NavigateToOwnerView() },
                {"Accommodation", ()=> _navigationService.NavigateToAccommodationView() },
                {"Add", ()=> _navigationService.NavigateToRegisterAccommodationView() },
                {"Help", ()=> _navigationService.NavigateToHelpView() },
                {"Requests", ()=> _navigationService.NavigateToRequestsView() },
                {"RateGuests", ()=> _navigationService.NavigateToGuestRatingView() },
                {"Exit", ()=> Window.GetWindow(this)?.Close() },
                 {"Forum",()=>_navigationService.NavigateToForumView() },
                    { "SuggestionsWindow",()=>_navigationService.NavigateToSuggestionView()},
                {"Logout", ()=> { new SignInForm().Show(); Window.GetWindow(this)?.Close(); } },
                {"Menu", ()=> _sidebarService.Show() }
            };

            _notificationServiceBell = new NotificationBellService(_user.Id);
            _notificationServiceBell.OnTotalCountChanged += count =>
            {
                Dispatcher.Invoke(() =>
                {
                    NotificationCountText.Text = count.ToString();
                    NotificationBadge.Visibility = count > 0 ? Visibility.Visible : Visibility.Collapsed;
                });
            };
            _notificationServiceBell.Refresh();
        }

        private void NavigationButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string key && _navigationMap.ContainsKey(key))
                _navigationMap[key].Invoke();
        }
        private void ApproveButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Zahtev je uspesno odobren.", "Informacija",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            if ((sender as Button)?.Tag is RescheduleRequestsViewModel.RescheduleRequestDisplay display)
                _viewModel.ApproveRequest(display);
        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Zahtev je uspesno odbijen.", "Informacija",
                   MessageBoxButton.OK, MessageBoxImage.Information);
            if ((sender as Button)?.Tag is RescheduleRequestsViewModel.RescheduleRequestDisplay display)
                _viewModel.RejectRequest(display);
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => _sidebarService.Hide();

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

    }
}
