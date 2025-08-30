using BookingApp.Model;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class GuestRatingView : UserControl
    {
        private readonly User _user; private readonly MobileHostWindow _hostWindow;
        private readonly GuestRatingViewModel _viewModel;
        private readonly SidebarService _sidebarService;
        private readonly AccommodationNavigationService _navigationService;
        private readonly Dictionary<string, Action> _navigationMap;

        public GuestRatingView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent(); 
            _user = user; 
            _hostWindow = hostWindow;
            _viewModel = new GuestRatingViewModel(_user); 
             DataContext = _viewModel;
            _sidebarService = new SidebarService(SidebarMenu);
            _navigationService = new AccommodationNavigationService(_user, _hostWindow);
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
            {"Menu",()=>_sidebarService.Show()},
            {"GeneratePdf",()=>{}}
        };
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
            try { _viewModel.SaveRating(res); ShowSuccess("Gost je uspešno ocenjen."); SwitchTab(true); }
            catch (Exception ex) { ShowError($"Greška pri ocenjivanju gosta: {ex.Message}"); }
        }

        private void ShowSuccess(string msg) => MessageBox.Show(msg);
        private void ShowError(string msg) => MessageBox.Show(msg);
    }
}
