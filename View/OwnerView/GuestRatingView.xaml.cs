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
           { "SuggestionsWindow",()=>_navigationService.NavigateToSuggestionView()},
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
            SwitchTab(false);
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

           
            var activeBackground = new SolidColorBrush(Color.FromRgb(232, 156, 174)); 
            var activeForeground = Brushes.White;
            var inactiveBackground = Brushes.Transparent;
            var inactiveForeground = new SolidColorBrush(Color.FromRgb(232, 156, 174));

            if (showReviews)
            {
                ReviewsTabButton.Background = activeBackground;
                ReviewsTabButton.Foreground = activeForeground;

                RatingsTabButton.Background = inactiveBackground;
                RatingsTabButton.Foreground = inactiveForeground;
            }
            else
            {
                RatingsTabButton.Background = activeBackground;
                RatingsTabButton.Foreground = activeForeground;

                ReviewsTabButton.Background = inactiveBackground;
                ReviewsTabButton.Foreground = inactiveForeground;
            }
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


        private void CancelRatingButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var reservation = button.DataContext as ReservationDTO;
            if (reservation == null) return;

         
            reservation.Cleanliness = 0;
            reservation.RuleRespect = 0;
            reservation.Comment = string.Empty;

         
            var expander = FindParent<Expander>(button);
            if (expander != null) expander.IsExpanded = false;

       
            var cleanlinessPanel = FindStarsPanel(expander, "CleanlinessStarsPanel");
            if (cleanlinessPanel != null)
                UpdateCleanlinessStars(reservation, cleanlinessPanel);

            var ruleRespectPanel = FindStarsPanel(expander, "RuleRespectStarsPanel");
            if (ruleRespectPanel != null)
                UpdateRuleRespectStars(reservation, ruleRespectPanel);
        }

       
        private Panel FindStarsPanel(DependencyObject parent, string panelName)
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is Panel p && p.Name == panelName)
                    return p;

                var result = FindStarsPanel(child, panelName);
                if (result != null) return result;
            }

            return null;
        }

        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            while (parent != null)
            {
                if (parent is T tParent)
                    return tParent;
                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }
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



        private void GenerateReportButton_Click(object sender, RoutedEventArgs e)
        {
            _reportsViewModel.GeneratePdfReportCommand.Execute(null);
        }


        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {

            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }

      


    }
}
