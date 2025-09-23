using BookingApp.Model;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class GuestRatingView : UserControl
    {
        private readonly User _user; private readonly MobileHostWindow _hostWindow;
        private readonly GuestRatingViewModel _viewModel;
        private readonly SidebarService _sidebarService;
        private readonly NavigationService _navigationService;
        private readonly Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationBellService;
        private readonly ReportsViewModel _reportsViewModel;


        public GuestRatingView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            _reportsViewModel = new ReportsViewModel(_user);
            DataContext = _reportsViewModel;
            _viewModel = new GuestRatingViewModel(_user);
            DataContext = _viewModel;

            _sidebarService = new SidebarService(SidebarMenu);
            _navigationService = new NavigationService(_user, _hostWindow);

           

            _navigationMap = new Dictionary<string, Action>{
        {"Back",()=>_navigationService.NavigateToOwnerView()},
        {"Home",()=>_navigationService.NavigateToOwnerView()},
        {"Accommodation",()=>_navigationService.NavigateToAccommodationView()},
        {"Add",()=>_navigationService.NavigateToRegisterAccommodationView()},
        {"Help",()=>_navigationService.NavigateToHelpView()},
        {"Requests",()=>_navigationService.NavigateToRequestsView()},
        {"RateGuests",()=>_navigationService.NavigateToGuestRatingView()},
        {"Exit",()=>Window.GetWindow(this)?.Close()},
        {"Logout",()=>{new SignInForm().Show();Window.GetWindow(this)?.Close();}},
          {"Forum",()=>_navigationService.NavigateToForumView() },
        {"Menu",()=>_sidebarService.Show()},
        {"GeneratePdf",()=>{}}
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

        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => _sidebarService.Hide();
        private void NavigationButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string key && _navigationMap.ContainsKey(key)) _navigationMap[key].Invoke();
        }

        private void SwitchTab(bool showReviews)
        {
            RatingsContent.Visibility = showReviews ? Visibility.Collapsed : Visibility.Visible;
            ReviewsContent.Visibility = showReviews ? Visibility.Visible : Visibility.Collapsed;
            RatingsTabButton.Background = showReviews ? Brushes.Transparent : (Brush)new BrushConverter().ConvertFromString("#E89CAE");
            ReviewsTabButton.Background = showReviews ? (Brush)new BrushConverter().ConvertFromString("#E89CAE") : Brushes.Transparent;
            RatingsTabButton.Foreground = showReviews ? Brushes.Black : Brushes.White;
            ReviewsTabButton.Foreground = showReviews ? Brushes.White : Brushes.Black;
            RatingsTabButton.FontWeight = showReviews ? FontWeights.Normal : FontWeights.Bold;
            ReviewsTabButton.FontWeight = showReviews ? FontWeights.Bold : FontWeights.Normal;
        }

        private void RatingsTabButton_Click(object sender, RoutedEventArgs e) => SwitchTab(false);
        private void ReviewsTabButton_Click(object sender, RoutedEventArgs e) => SwitchTab(true);

        private void CommentBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox box && box.Foreground == Brushes.Gray) { box.Text = ""; box.Foreground = Brushes.Black; }
        }
        private void CommentBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox box && string.IsNullOrWhiteSpace(box.Text)) { box.Text = "Komentar"; box.Foreground = Brushes.Gray; }
        }

        private void SaveRatingButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.DataContext is not ReservationDTO res) { ShowError("Greška: nije moguće pronaći podatke o rezervaciji."); return; }
            TrySaveRating(res);
        }
        private void TrySaveRating(ReservationDTO res)
        {
            try
            {
                _viewModel.SaveRating(res); 
                ShowSuccess("Gost je uspešno ocenjen.");
                SwitchTab(true);

               
              
            }
            catch (Exception ex)
            {
                ShowError($"Greška pri ocenjivanju gosta: {ex.Message}");
            }
        }


        private void ShowSuccess(string msg) => MessageBox.Show(msg);
        private void ShowError(string msg) => MessageBox.Show(msg);

      


        private void CleanlinessStar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton clickedStar && clickedStar.DataContext is ReservationDTO reservation)
            {
                int clickedRating = int.Parse(clickedStar.Tag.ToString()!);

                if (reservation.Cleanliness == clickedRating)
                    reservation.Cleanliness = 0;
                else
                    reservation.Cleanliness = clickedRating;

                UpdateCleanlinessStars(reservation, clickedStar.Parent as Panel);
            }
        }

        private void UpdateCleanlinessStars(ReservationDTO reservation, Panel starsPanel)
        {
            int rating = reservation.Cleanliness;

            foreach (ToggleButton star in starsPanel.Children)
            {
                int starNumber = int.Parse(star.Tag.ToString()!);
                star.IsChecked = starNumber <= rating;
                star.Content = starNumber <= rating ? "★" : "☆";
                star.Foreground = starNumber <= rating ? Brushes.Gold : Brushes.Gray;
            }
        }
        private void RuleRespectStar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton clickedStar && clickedStar.DataContext is ReservationDTO reservation)
            {
                int clickedRating = int.Parse(clickedStar.Tag.ToString()!);

                if (reservation.RuleRespect == clickedRating)
                    reservation.RuleRespect = 0;
                else
                    reservation.RuleRespect = clickedRating;

                UpdateRuleRespectStars(reservation, clickedStar.Parent as Panel);
            }
        }


        private void UpdateRuleRespectStars(ReservationDTO reservation, Panel starsPanel)
        {
            int rating = reservation.RuleRespect;

            foreach (ToggleButton star in starsPanel.Children)
            {
                int starNumber = int.Parse(star.Tag.ToString()!);
                star.IsChecked = starNumber <= rating;
                star.Content = starNumber <= rating ? "★" : "☆";
                star.Foreground = starNumber <= rating ? Brushes.Gold : Brushes.Gray;
            }

        }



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
