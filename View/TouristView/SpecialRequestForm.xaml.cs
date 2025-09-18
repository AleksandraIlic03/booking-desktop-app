using BookingApp.Model;
using BookingApp.Model.TouristModel;
using BookingApp.ViewModels.TouristViewModel;
using System.Windows;

namespace BookingApp.View.TouristView
{
    public partial class SpecialRequestForm : Window
    {
        private readonly SpecialRequestFormViewModel _viewModel;

        public SpecialRequestForm(UserDTO user)
        {
            InitializeComponent();
            Title = "Special Tour Request Form";
            _viewModel = new SpecialRequestFormViewModel(user);
            DataContext = _viewModel;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var specialRequestsWindow = new SpecialRequestsWindow(_viewModel.LoggedInUser);
            specialRequestsWindow.Show();
            Close();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            var touristHome = new TouristHome(_viewModel.LoggedInUser);
            touristHome.Show();
            Close();
        }

        private void Notifications_Click(object sender, RoutedEventArgs e)
        {
            var notificationWindow = new TouristNotificationWindow();
            notificationWindow.Show();
        }

        private void AddTourist_Click(object sender, RoutedEventArgs e) => _viewModel.AddTourist();
        private void RemoveTourist_Click(object sender, RoutedEventArgs e) => _viewModel.RemoveTourist();
        private void Submit_Click(object sender, RoutedEventArgs e) => _viewModel.ReserveTour(this);
    }
}
