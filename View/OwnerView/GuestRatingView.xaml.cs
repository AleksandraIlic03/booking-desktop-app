using BookingApp.Model;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class GuestRatingView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        private readonly GuestRatingViewModel _viewModel;

        public GuestRatingView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;

           
            _viewModel = new GuestRatingViewModel(_user);
            this.DataContext = _viewModel;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {

            var signInForm = new SignInForm();
            signInForm.Show();


            Window.GetWindow(this)?.Close();
        }

        private void SaveRatingButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button) return;

            if (button.DataContext is not ReservationDTO reservationDTO)
            {
                ShowError("Greška: nije moguće pronaći podatke o rezervaciji.");
                return;
            }

            TrySaveRating(reservationDTO);
        }

        private void TrySaveRating(ReservationDTO reservationDTO)
        {
            try
            {
                _viewModel.SaveRating(reservationDTO);
                ShowSuccess("Gost je uspešno ocenjen.");
                SwitchToReviewsTab();
            }
            catch (Exception ex)
            {
                ShowError($"Greška pri ocenjivanju gosta: {ex.Message}");
            }
        }

        private void ShowSuccess(string message) => MessageBox.Show(message);
        private void ShowError(string message) => MessageBox.Show(message);

        private void SwitchToReviewsTab()
        {
            RatingsTabButton.Background = Brushes.Transparent;
            RatingsTabButton.Foreground = Brushes.Black;
            RatingsTabButton.FontWeight = FontWeights.Normal;

            ReviewsTabButton.Background = (Brush)new BrushConverter().ConvertFromString("#B39DDB");
            ReviewsTabButton.Foreground = Brushes.White;
            ReviewsTabButton.FontWeight = FontWeights.Bold;

            RatingsContent.Visibility = Visibility.Collapsed;
            ReviewsContent.Visibility = Visibility.Visible;
        }


        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
                window.NavigateTo(new OwnerView(_user, _hostWindow));
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
                window.NavigateTo(new OwnerView(_user, _hostWindow));
        }

        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
                window.NavigateTo(new AccommodationView(_user, window));
        }

        private void CommentBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox box && box.Foreground == Brushes.Gray)
            {
                box.Text = "";
                box.Foreground = Brushes.Black;
            }
        }

        private void CommentBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox box && string.IsNullOrWhiteSpace(box.Text))
            {
                box.Text = "Komentar";
                box.Foreground = Brushes.Gray;
            }
        }

        private void RatingsTabButton_Click(object sender, RoutedEventArgs e)
        {
            RatingsContent.Visibility = Visibility.Visible;
            ReviewsContent.Visibility = Visibility.Collapsed;

            RatingsTabButton.Background = (Brush)new BrushConverter().ConvertFromString("#E89CAE");
            RatingsTabButton.Foreground = Brushes.White;
            RatingsTabButton.FontWeight = FontWeights.Bold;

            ReviewsTabButton.Background = Brushes.Transparent;
            ReviewsTabButton.Foreground = Brushes.Black;
            ReviewsTabButton.FontWeight = FontWeights.Normal;
        }

        private void ReviewsTabButton_Click(object sender, RoutedEventArgs e)
        {
            RatingsContent.Visibility = Visibility.Collapsed;
            ReviewsContent.Visibility = Visibility.Visible;

            ReviewsTabButton.Background = (Brush)new BrushConverter().ConvertFromString("#E89CAE");
            ReviewsTabButton.Foreground = Brushes.White;
            ReviewsTabButton.FontWeight = FontWeights.Bold;

            RatingsTabButton.Background = Brushes.Transparent;
            RatingsTabButton.Foreground = Brushes.Black;
            RatingsTabButton.FontWeight = FontWeights.Normal;
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);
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

            if (SidebarMenu.RenderTransform is TranslateTransform transform)
            {
                transform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var registerAccommodationView = new RegisterAccommodationView(_user, _hostWindow, typeof(OwnerView));
            _hostWindow.NavigateTo(registerAccommodationView);
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            var helpView = new HelpView(_user, Window.GetWindow(this) as MobileHostWindow);
            (_hostWindow).NavigateTo(helpView);
        }

        private void SuggestionsButton_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void GeneratePdfButton_Click(object sender, RoutedEventArgs e)
        {
           
        }

        private void RequestsButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
                window.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }

        private void RateGuestsButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
                window.NavigateTo(new GuestRatingView(_user, _hostWindow));
        }

        private void RateGuest_Click(object sender, RoutedEventArgs e)
        {
           
        }
    }
}
