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
    public partial class NotificationsView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        private GuestRatingRepository _guestRatingRepository;
        private static bool _hasShownRatingReminder = false;
        private SidebarService _sidebarService;
        private NavigationService _navigationService;
        private Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationServiceBell;
        private readonly ReportsViewModel _reportsViewModel;
        private NavigationServiceNotifications _navigationServiceNotifications;
        public NotificationsView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            _reportsViewModel = new ReportsViewModel(_user);
            DataContext = _reportsViewModel;
            DateTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy");
            _guestRatingRepository = new GuestRatingRepository();
            UpdateNeocenjeniGostiCount();
            LoadRequestCounts();
            UpdateNoviForumiCount();
            UpdatePredloziSistemaCount();
            _navigationServiceNotifications = new NavigationServiceNotifications(_hostWindow); 
            _navigationServiceNotifications.NavigateTo(this); 
            _navigationService = new NavigationService(_user, _hostWindow);
            _sidebarService = new SidebarService(SidebarMenu);
            _navigationMap = new Dictionary<string, Action>
            {
                {"Back", ()=> { if (_navigationServiceNotifications.CanGoBack()) _navigationServiceNotifications.GoBack(); }}, 
                {"Accommodation", ()=>_navigationService.NavigateToAccommodationView()},
                {"Add", ()=>_navigationService.NavigateToRegisterAccommodationView()},
                {"Help", ()=>_navigationService.NavigateToHelpView()},
                {"Requests", ()=>_navigationService.NavigateToRequestsView()},
                {"RateGuests", ()=>_navigationService.NavigateToGuestRatingView()},
                  {"Forum",()=>_navigationService.NavigateToForumView() },
                     { "SuggestionsWindow",()=>_navigationService.NavigateToSuggestionView()},
                {"Exit", ()=>Application.Current.Shutdown()},
                {"Logout", ()=>{ new SignInForm().Show(); Window.GetWindow(this)?.Close(); }},
                {"Menu", ()=>_sidebarService.Show()},
                { "Home",()=> _navigationService.NavigateToOwnerView() },
                {"GeneratePdf", ()=>{}}, 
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
        private void NeocenjeniGosti_Click(object sender, RoutedEventArgs e) => (_hostWindow as MobileHostWindow)?.NavigateTo(new GuestRatingView(_user, _hostWindow));
        private void ZahteviPomeranje_Click(object sender, RoutedEventArgs e) => _hostWindow.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
        private void UpdateNotificationBadge(int count)
        {
            NotificationBadge.Visibility = count > 0 ? Visibility.Visible : Visibility.Collapsed;
            NotificationCountText.Text = count > 0 ? count.ToString() : string.Empty;
        }
        private void UpdateNoviForumiCount()
        {
            var forumRepo = new ForumRepository();
            int totalForums = forumRepo.GetAll().Count;
            NoviForumiCountTextBlock.Text = totalForums.ToString();
        }
        private void UpdatePredloziSistemaCount()
        {
            var suggestionsVM = new SuggestionsWindowViewModel(_user.Id);
            int count = suggestionsVM.OpenSuggestions.Count + suggestionsVM.CloseSuggestions.Count;
            PredloziSistemaCountTextBlock.Text = count.ToString();
        }
        private void PredloziSistema_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateToSuggestionView();
        }
        private void NoviForumi_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateToForumView();
        }
    }
}
