using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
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
    /// <summary>
    /// Interaction logic for OwnerView.xaml
    /// </summary>
    public partial class OwnerView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        private bool _isMouseOverToast = false;
        private CancellationTokenSource? _hideToastCts = null;
        private GuestRatingRepository _guestRatingRepository;

        private static bool _hasShownRatingReminder = false;
        private NotificationService _notificationService;

        public OwnerView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;

            DateTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy");
            UserNameTextBlock.Text = _user.Username;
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

            if (!_hasShownRatingReminder)
            {
                _ = ShowRatingReminderToast();
                _hasShownRatingReminder = true;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
           
            var signInForm = new SignInForm();
            signInForm.Show();

           
            Window.GetWindow(this)?.Close();
        }

        private void UpdateNeocenjeniGostiCount()
        {
            var reservationRepo = new ReservationRepository();

            var now = DateTime.Now;
            var pendingReservations = reservationRepo.GetPendingReviewsByOwner(_user.Id)
                .Where(r => (now - r.EndDate).TotalDays <= 5 && (now - r.EndDate).TotalDays >= 0)
                .ToList();

            NeocenjeniGostiCountTextBlock.Text = pendingReservations.Count.ToString();
        }
        private void LoadRequestCounts()
        {
            
            RescheduleRequestRepository repo = new RescheduleRequestRepository();
            int brojZahteva = repo.GetByOwnerId(_user.Id)
                       .Count(r => r.Status == RequestStatus.Pending);


            ZahteviPomeranjeCountTextBlock.Text = brojZahteva.ToString();
        }

        private async Task ShowRatingReminderToast()
        {
            var ungraded = GetUnratedGuestStays();

            if (!ungraded.Any()) return;

            string toastMessage = BuildToastMessage(ungraded);
            ShowToast(toastMessage);

            _hideToastCts?.Cancel();
            _hideToastCts = new CancellationTokenSource();

            try
            {
                await Task.Delay(7000, _hideToastCts.Token);

                while (_isMouseOverToast && !_hideToastCts.IsCancellationRequested)
                {
                    await Task.Delay(500);
                }

                if (!_hideToastCts.IsCancellationRequested)
                    ToastNotification.Visibility = Visibility.Collapsed;
            }
            catch (TaskCanceledException) { }
        }

        private List<Reservation> GetUnratedGuestStays()
        {
            var reservationRepo = new ReservationRepository();
            var guestRatingRepo = new GuestRatingRepository();
            var now = DateTime.Now;

            return reservationRepo.GetGuestStaysForOwner(_user.Id)
                .Where(s => !guestRatingRepo.HasRating(s.Id))
                .Where(s => (now - s.EndDate).TotalDays <= 5 && (now - s.EndDate).TotalDays >= 0)
                .ToList();
        }

        private string BuildToastMessage(List<Reservation> ungraded)
        {
            var now = DateTime.Now;
            var groupByDaysLeft = ungraded
                .GroupBy(s => 5 - (int)(now - s.EndDate).TotalDays)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count());

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"🔔 Broj neocenjenih gostiju: {ungraded.Count}");

            foreach (var kvp in groupByDaysLeft.Where(kvp => kvp.Key == 1 || kvp.Key == 2))
            {
                string dayText = kvp.Key == 1 ? "⚠️ Ističe za 1 dan" : $"📅 Ističe za {kvp.Key} dana";
                sb.AppendLine($"{dayText}: {kvp.Value} {(kvp.Value == 1 ? "gost" : "gosta")}");
            }

            return sb.ToString();
        }

        private void ShowToast(string message)
        {
            ToastMessageText.Text = message;
            ToastNotification.Visibility = Visibility.Visible;
        }



        private void ToastNotification_MouseEnter(object sender, MouseEventArgs e)
        {
            _notificationService.SetMouseOver(true);
        }

        private void ToastNotification_MouseLeave(object sender, MouseEventArgs e)
        {
            _notificationService.SetMouseOver(false);
        }

        private void ToastButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new GuestRatingView(_user, _hostWindow));
            }
        }

        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            var accommodationView = new AccommodationView(_user, Window.GetWindow(this) as MobileHostWindow);
            (Window.GetWindow(this) as MobileHostWindow).NavigateTo(accommodationView);
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
          
        }

        private void RateGuestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new GuestRatingView(_user,_hostWindow));
            }
        }

        private void RequestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
            }
        }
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

            var transform = SidebarMenu.RenderTransform as TranslateTransform;
            if (transform != null)
            {
                transform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, animation);
            }
        }


        private void SuggestionsButton_Click(object sender, RoutedEventArgs e)
        {
        }

        private void ForumsButton_Click(object sender, RoutedEventArgs e)
        {
            var registerAccommodationView = new RegisterAccommodationView(_user, _hostWindow, typeof(OwnerView));
            _hostWindow.NavigateTo(registerAccommodationView);
        }

        private void NeocenjeniGosti_Click(object sender, RoutedEventArgs e)
        {
            var guestRatingView = new GuestRatingView(_user, _hostWindow);
            (Window.GetWindow(this) as MobileHostWindow).NavigateTo(guestRatingView);
        }

        private void ZahteviPomeranje_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
            }
        }

        private void PredloziSistema_Click(object sender, RoutedEventArgs e)
        {
        }

        private void NoviForumi_Click(object sender, RoutedEventArgs e)
        {
        }

        private void UserPanel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Visible;
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }

        private void Sidebar_Home_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }

        private void Sidebar_Reports_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }

        private void Sidebar_Customers_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }

        private void Sidebar_Leads_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }

        private void Sidebar_Products_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }

        private void Sidebar_Settings_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var registerAccommodationView = new RegisterAccommodationView(_user, _hostWindow, typeof(OwnerView));
            _hostWindow.NavigateTo(registerAccommodationView);
        }
        private void GeneratePdfButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            var helpView = new HelpView(_user, Window.GetWindow(this) as MobileHostWindow);
            (Window.GetWindow(this) as MobileHostWindow).NavigateTo(helpView);
        }


        private void ToastCloseButton_Click(object sender, RoutedEventArgs e)
        {
            ToastNotification.Visibility = Visibility.Collapsed;
        }


    }
}
