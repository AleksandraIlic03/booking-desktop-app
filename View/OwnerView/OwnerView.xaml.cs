using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;


namespace BookingApp.View
{
    public partial class OwnerView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        private GuestRatingRepository _guestRatingRepository;
        private static bool _hasShownRatingReminder = false;
        private NotificationService _notificationService;
        private SidebarService _sidebarService;
        private NavigationService _navigationService;
        private Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationServiceBell;
        private readonly ReportsViewModel _reportsViewModel;


        private MainDashboardViewModel _vm;

        public OwnerView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            _reportsViewModel = new ReportsViewModel(_user);

            _reportsViewModel = new ReportsViewModel(_user);
            ReportsButton.DataContext = _reportsViewModel;


            _vm = new MainDashboardViewModel();
            this.DataContext = _vm;
          


            DateTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy");
             Panel.SetZIndex(SidebarMenu, 100);
             WelcomeTextBlock.Text = $"Dobrodošli, {_user.Username}!";
            _guestRatingRepository = new GuestRatingRepository();
             UpdateNeocenjeniGostiCount();
             LoadRequestCounts();
            _notificationService = new NotificationService();
            _notificationService.OnShowToast += message =>
            {
                Dispatcher.Invoke(() =>
                {
                    ToastMessageText.Text = message;
                    ToastNotification.Visibility = Visibility.Visible;
                });
            };
            _notificationService.OnHideToast += () =>
            {
                Dispatcher.Invoke(() =>
                {
                    ToastNotification.Visibility = Visibility.Collapsed;
                });
            };
            ToastNotification.MouseEnter += (s, e) => _notificationService.SetMouseOver(true);
            ToastNotification.MouseLeave += (s, e) => _notificationService.SetMouseOver(false);
            if (!_hasShownRatingReminder)
            {
                ShowUnratedGuestsToast();
                _hasShownRatingReminder = true;
            }
            _navigationService = new NavigationService(_user, _hostWindow);
            _sidebarService = new SidebarService(SidebarMenu);
            _navigationMap = new Dictionary<string, Action>
            {
                {"Back", ()=>_navigationService.NavigateToOwnerView()},
                {"Accommodation", ()=>_navigationService.NavigateToAccommodationView()},
                {"Add", ()=>_navigationService.NavigateToRegisterAccommodationView()},
                {"Help", ()=>_navigationService.NavigateToHelpView()},
                {"Requests", ()=>_navigationService.NavigateToRequestsView()},
                {"RateGuests", ()=>_navigationService.NavigateToGuestRatingView()},
                {"Exit", ()=>Application.Current.Shutdown()},
                {"Logout", ()=>{ new SignInForm().Show(); Window.GetWindow(this)?.Close(); }},
                {"Menu", ()=>_sidebarService.Show()},
                 {"Home", ()=>_navigationService.NavigateToOwnerView()},
                    { "SuggestionsWindow",()=>_navigationService.NavigateToSuggestionView()},
                {"GeneratePdf", ()=>{}},
                 {"Forum", ()=>_hostWindow.NavigateTo(new ForumView(_user, _hostWindow))}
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
            {
                _navigationMap[key].Invoke();
            }
        }
        private void ToastCloseButton_Click(object sender, RoutedEventArgs e)
        {
            _notificationService.CancelHide();
            ToastNotification.Visibility = Visibility.Collapsed;
        }
        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => _sidebarService.Hide();
        private void UpdateNeocenjeniGostiCount()
        {
            int count = new ReservationRepository()
                .GetPendingReviewsByOwner(_user.Id)
                .Count(r => (DateTime.Now - r.EndDate).TotalDays is >= 0 and <= 5);

            NeocenjeniGostiCountTextBlock.Text = count.ToString();
            UpdateNotificationBadge(count);
        }

        private void LoadRequestCounts() => ZahteviPomeranjeCountTextBlock.Text = new RescheduleRequestRepository().GetByOwnerId(_user.Id).Count(r => r.Status == RequestStatus.Pending).ToString();
        private void ShowUnratedGuestsToast()
        {
            var ungraded = _notificationService.GetUnratedGuestStays(_user.Id);
            if (!ungraded.Any()) return;
            _ = _notificationService.ShowToastAsync(_notificationService.BuildUnratedGuestsMessage(ungraded));
        }
        private void NeocenjeniGosti_Click(object sender, RoutedEventArgs e) => (_hostWindow as MobileHostWindow)?.NavigateTo(new GuestRatingView(_user, _hostWindow));
        private void ZahteviPomeranje_Click(object sender, RoutedEventArgs e) => _hostWindow.NavigateTo(new RescheduleRequestsView(_user, _hostWindow)); 
              private void OpenForum_Click(object sender, RoutedEventArgs e) => _hostWindow.NavigateTo(new ForumView(_user, _hostWindow));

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
        private void OpenSuggestions_Click(object sender, RoutedEventArgs e)
        {
            
            _hostWindow.NavigateTo(new SuggestionsWindow(_user, _hostWindow));

           
        }

    }
}