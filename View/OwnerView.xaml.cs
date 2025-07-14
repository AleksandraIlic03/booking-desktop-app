using BookingApp.Model;
using BookingApp.Repository;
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

            

            if (!_hasShownRatingReminder)
            {
                _ = ShowRatingReminderToast();
                _hasShownRatingReminder = true;
            }
        }

       

        private void UpdateNeocenjeniGostiCount()
        {
            var guestStayRepo = new GuestStayRepository();
            var guestRatingRepo = new GuestRatingRepository();

            var now = DateTime.Now;
            var allStays = guestStayRepo.GetGuestStaysForOwner(_user.Id);

            var ungraded = allStays
                .Where(s => !guestRatingRepo.HasRating(s.Id)) // nema ocene
                .Where(s => (now - s.EndDate).TotalDays <= 5 && (now - s.EndDate).TotalDays >= 0) // još uvek nije isteklo
                .ToList();

            NeocenjeniGostiCountTextBlock.Text = ungraded.Count.ToString();
        }

        private async Task ShowRatingReminderToast()
        {
            var guestStayRepo = new GuestStayRepository();
            var guestRatingRepo = new GuestRatingRepository();

            var now = DateTime.Now;
            var allStays = guestStayRepo.GetGuestStaysForOwner(_user.Id);

            var ungraded = allStays
                .Where(s => !guestRatingRepo.HasRating(s.Id))
                .Where(s => (now - s.EndDate).TotalDays <= 5 && (now - s.EndDate).TotalDays >= 0)
                .ToList();

            if (ungraded.Count == 0)
                return;

            var groupByDaysLeft = ungraded
                .GroupBy(s => 5 - (int)(now - s.EndDate).TotalDays)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count());

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"🔔 Broj neocenjenih gostiju: {ungraded.Count}");

            foreach (var kvp in groupByDaysLeft.Where(g => g.Key == 1 || g.Key == 2))
            {
                string dayText = kvp.Key == 1 ? "⚠️ Ističe za 1 dan" : $"📅 Ističe za {kvp.Key} dana";
                sb.AppendLine($"{dayText}: {kvp.Value} {(kvp.Value == 1 ? "gost" : "gosta")}");
            }

            ToastMessageText.Text = sb.ToString();
            ToastNotification.Visibility = Visibility.Visible;

            _hideToastCts?.Cancel();
            _hideToastCts = new CancellationTokenSource();

            try
            {
                await Task.Delay(7000, _hideToastCts.Token);

                while (_isMouseOverToast)
                {
                    await Task.Delay(500);
                }

                ToastNotification.Visibility = Visibility.Collapsed;
            }
            catch (TaskCanceledException)
            {
                // Ignoriši
            }
        }

        private void ToastNotification_MouseEnter(object sender, MouseEventArgs e)
        {
            _isMouseOverToast = true;
            _hideToastCts?.Cancel();
        }

        private void ToastNotification_MouseLeave(object sender, MouseEventArgs e)
        {
            _isMouseOverToast = false;

            _hideToastCts?.Cancel();
            _hideToastCts = new CancellationTokenSource();

            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(2000, _hideToastCts.Token);
                    Dispatcher.Invoke(() =>
                    {
                        if (!_isMouseOverToast)
                            ToastNotification.Visibility = Visibility.Collapsed;
                    });
                }
                catch (TaskCanceledException)
                {
                    // Otkaži, ne radi ništa
                }
            });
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
            // Početna - možeš dodati navigaciju ili ostaviti prazno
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
            // Implementiraj ako treba
        }

        private void SuggestionsButton_Click(object sender, RoutedEventArgs e)
        {
            // Implementiraj ako treba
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
            // Implementiraj ako treba
        }

        private void PredloziSistema_Click(object sender, RoutedEventArgs e)
        {
            // Implementiraj ako treba
        }

        private void NoviForumi_Click(object sender, RoutedEventArgs e)
        {
            // Implementiraj ako treba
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

      
       

       
    }
}
