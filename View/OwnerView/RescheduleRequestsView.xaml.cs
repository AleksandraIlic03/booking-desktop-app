using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for RescheduleRequestsView.xaml
    /// </summary>
    public partial class RescheduleRequestsView : UserControl
    {
        private User _user;
        private MobileHostWindow _hostWindow;
        private RescheduleRequestsViewModel _viewModel;

        public RescheduleRequestsView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;

            _viewModel = new RescheduleRequestsViewModel();
            this.DataContext = _viewModel;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {

            var signInForm = new SignInForm();
            signInForm.Show();


            Window.GetWindow(this)?.Close();
        }

        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
            {
                window.NavigateTo(new AccommodationView(_user, window));
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
            {
                window.NavigateTo(new OwnerView(_user, _hostWindow));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
            {
                window.NavigateTo(new OwnerView(_user, _hostWindow));
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void ApproveButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is RescheduleRequestsViewModel.RescheduleRequestDisplay selectedDisplay)
            {
                _viewModel.ApproveRequest(selectedDisplay);
            }

        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is RescheduleRequestsViewModel.RescheduleRequestDisplay selectedDisplay)
            {
                _viewModel.RejectRequest(selectedDisplay);
            }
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

            var transform = SidebarMenu.RenderTransform as TranslateTransform;
            if (transform != null)
            {
                transform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, animation);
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
            (Window.GetWindow(this) as MobileHostWindow).NavigateTo(helpView);
        }

        private void SuggestionsButton_Click(object sender, RoutedEventArgs e)
        {
        }

        private void GeneratePdfButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RequestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
            }
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }


        private void RateGuestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new GuestRatingView(_user, _hostWindow));
            }
        }


    }
}
