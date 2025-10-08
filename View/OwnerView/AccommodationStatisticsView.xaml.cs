using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using BookingApp.Model;
using BookingApp.DTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels.OwnerViewModels;
using LiveCharts;
using BookingApp.Repository.GuestRepository;
using System.Collections.Generic;
using BookingApp.Service.OwnerService.OwnerHelper;
namespace BookingApp.View
{
    public partial class AccommodationStatisticsView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        private ObservableCollection<AccommodationDTO> _accommodations;
        private readonly AccommodationUIService _service;
        private readonly Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationBellService;
        private YearlyStatisticsViewModel _viewModel;
        private YearlyStatisticsViewModel VM => (YearlyStatisticsViewModel)DataContext;
        private MonthlyStatisticsViewModel _monthlyViewModel;
        private MonthlyStatisticsViewModel MVM => (MonthlyStatisticsViewModel)MonthlyStatsContent.DataContext;
        private ObservableCollection<int> AllYears;
        private ICollectionView _yearsView;
        private readonly AccommodationStatUIService _accommodationService;
        public AccommodationStatisticsView(User user, MobileHostWindow hostWindow, int accommodationId)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            var reservationRepo = new ReservationRepository();
            var rescheduleRepo = new RescheduleRequestRepository();
            var statisticsService = new StatisticsService(reservationRepo, rescheduleRepo);
            _viewModel = new YearlyStatisticsViewModel(statisticsService, accommodationId);
            DataContext = _viewModel;
            _monthlyViewModel = new MonthlyStatisticsViewModel(statisticsService, accommodationId);
            _accommodationService = new AccommodationStatUIService();
            MonthlyStatsContent.DataContext = _monthlyViewModel;
            YearlyStatsContent.Visibility = Visibility.Visible;
            MonthlyStatsContent.Visibility = Visibility.Collapsed;
            AllYears = new ObservableCollection<int>(_viewModel.YearlyStats.Select(y => y.Year));
            _yearsView = CollectionViewSource.GetDefaultView(AllYears);
            _service = new AccommodationUIService(_user, _hostWindow, SidebarMenu);
            _navigationMap = new Dictionary<string, Action>
            {
                { "Help",()=>_service.Navigation.NavigateToHelpView() },
                { "Requests",()=>_service.Navigation.NavigateToRequestsView() },
                { "RateGuests",()=>_service.Navigation.NavigateToGuestRatingView() },
                { "RegisterAccommodation",()=>_service.Navigation.NavigateToRegisterAccommodationView() },
                { "OwnerView",()=>_service.Navigation.NavigateToOwnerView() },
                { "SuggestionsWindow",()=>_service.Navigation.NavigateToSuggestionView()},
                { "AccommodationView",()=>_service.Navigation.NavigateToAccommodationView() },
                { "Logout",()=>{ new SignInForm().Show(); Window.GetWindow(this)?.Close(); } },
                { "Forum",()=>_service.Navigation.NavigateToForumView() },
                { "Exit",()=>Window.GetWindow(this)?.Close() },
                { "Home",()=>_hostWindow.MainContent.Content=new OwnerView(_user,_hostWindow) },
                { "Details",()=> _service.Navigation.NavigateAccDetails()},
                { "Suggestions",()=>{} },
                { "GeneratePdf",()=>{} }
            };
            LoadAccommodations();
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
            YearlyStatsTabButton_Click(YearlyStatsTabButton, null);
        }
        private void LoadAccommodations()
        {
            _accommodations = _accommodationService.LoadAccommodations(_user.Id);
            _service.Images.StartImageRotation(_accommodationService.LoadAccommodations(_user.Id));
        }
        private void NextYears_Click(object sender, RoutedEventArgs e) => VM.NextYears();
        private void PrevYears_Click(object sender, RoutedEventArgs e) => VM.PrevYears();
        private void NextMonths_Click(object sender, RoutedEventArgs e) => MVM.NextMonths();
        private void PrevMonths_Click(object sender, RoutedEventArgs e) => MVM.PrevMonths();
        private void MenuButton_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Show();
        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Hide();
        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string dest && _navigationMap.ContainsKey(dest))
            {
                _service.Images?.StopImageRotation();
                _navigationMap[dest].Invoke();
            }
        }
        private void NotificationButton_Click(object sender, RoutedEventArgs e) => (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        private void SetActiveTab(Button active, Button inactive, UIElement activeContent, UIElement inactiveContent)
        {
            active.Background = new SolidColorBrush(Color.FromRgb(232, 156, 174));
            active.Foreground = Brushes.White;
            inactive.Background = Brushes.Transparent;
            inactive.Foreground = new SolidColorBrush(Color.FromRgb(232, 156, 174));
            activeContent.Visibility = Visibility.Visible;
            inactiveContent.Visibility = Visibility.Collapsed;
        }
        private void YearlyStatsTabButton_Click(object sender, RoutedEventArgs e) => SetActiveTab(YearlyStatsTabButton, MonthlyStatsTabButton, YearlyStatsContent, MonthlyStatsContent);
        private void MonthlyStatsTabButton_Click(object sender, RoutedEventArgs e) => SetActiveTab(MonthlyStatsTabButton, YearlyStatsTabButton, MonthlyStatsContent, YearlyStatsContent);
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }
        private void ScrollToTopButton_Click(object sender, RoutedEventArgs e)
        {
            if (YearlyStatsContent.Visibility == Visibility.Visible)
                YearlyScrollViewer?.ScrollToTop();
            else if (MonthlyStatsContent.Visibility == Visibility.Visible)
                MonthlyScrollViewer?.ScrollToTop();
        }
        private void DetaljiButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is YearStatisticsDTO yearStat)
            {
                MonthlyStatsTabButton_Click(MonthlyStatsTabButton, null);
                MVM.SelectedYear = yearStat.Year;
            }
        }
    }
}
