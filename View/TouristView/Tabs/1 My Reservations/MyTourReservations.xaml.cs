using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.View.TouristView;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for MyTourReservations.xaml
    /// </summary>
    public partial class MyTourReservations : Page
    {
        private readonly MyTourReservationsViewModel _viewModel;

        public MyTourReservations(UserDTO user)
        {
            InitializeComponent();
            _viewModel = new MyTourReservationsViewModel(user);
            DataContext = _viewModel;
        }

        private void Rating_Click(object sender, RoutedEventArgs e)
            => _viewModel.RateSelectedTour();

        private void View_Click(object sender, RoutedEventArgs e)
            => _viewModel.ViewSelectedReservation();


        private void Home_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.GoHome();
        }

        private void Notifications_Click(object sender, RoutedEventArgs e)
            => _viewModel.ShowNotifications();
    }
}
