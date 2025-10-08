using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service;
using BookingApp.Service.GuestService;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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
        private ForumToastService _forumToastService;
        private CancelToastService _cancelToastService;

        public OwnerView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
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
            LoadSuggestionsCount();
            UpdateNoviForumiCount();
            _notificationService = new NotificationService();
            _notificationService.BindToUI(ToastNotification, ToastMessageText, ToastCloseButton);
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
                {"SuggestionsWindow",()=>_navigationService.NavigateToSuggestionView()},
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
            var forumNotificationService = new ForumNotificationService(_notificationService);
            _forumToastService = new ForumToastService(forumNotificationService);
            _forumToastService.BindToUI(ForumToastNotification, ForumToastMessageText, ForumToastCloseButton, _user.Id);
            _forumToastService.ShowUnreadNotifications(_user.Id);

            var cancelNotificationService = new CancelNotificationService(_notificationService);
            _cancelToastService = new CancelToastService(cancelNotificationService);
            _cancelToastService.BindToUI(CancelToastNotification, CancelToastMessageText, CancelToastCloseButton, _user.Id);
            _cancelToastService.ShowUnreadNotifications(_user.Id);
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
        private void LoadSuggestionsCount()
        {
            var suggestionsVM = new SuggestionsWindowViewModel();
            int count = suggestionsVM.OpenSuggestions.Count + suggestionsVM.CloseSuggestions.Count;
            SuggestionsCountTextBlock.Text = count.ToString();
        }
        private void NeocenjeniGosti_Click(object sender, RoutedEventArgs e) => (_hostWindow as MobileHostWindow)?.NavigateTo(new GuestRatingView(_user, _hostWindow));
        private void ZahteviPomeranje_Click(object sender, RoutedEventArgs e) => _hostWindow.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
        private void OpenForum_Click(object sender, RoutedEventArgs e)
        {
            _forumToastService.MarkAllAsRead(_user.Id);
            _hostWindow.NavigateTo(new ForumView(_user, _hostWindow));
        }
        private void UpdateNoviForumiCount()
        {
            var forumRepo = new ForumRepository();
            int totalForums = forumRepo.GetAll().Count; 
            NoviForumiCountTextBlock.Text = totalForums.ToString();
        }
        private void NotificationButton_Click(object sender, RoutedEventArgs e) => (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        private void UpdateNotificationBadge(int count)
        {
            NotificationBadge.Visibility = count > 0 ? Visibility.Visible : Visibility.Collapsed;
            NotificationCountText.Text = count.ToString();
        }
        private void OpenSuggestions_Click(object sender, RoutedEventArgs e) => _hostWindow.NavigateTo(new SuggestionsWindow(_user, _hostWindow));
    }
}