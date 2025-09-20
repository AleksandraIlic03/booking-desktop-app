using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.ViewModels;
using BookingApp.ViewModels.TouristViewModel;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class TourSearch : Page
    {
        private readonly TourSearchViewModel _vm;

        public TourSearch(UserDTO user)
        {
            InitializeComponent();
            _vm = new TourSearchViewModel(user);
            DataContext = _vm;
        }

        private void Search_Click(object sender, RoutedEventArgs e) => _vm.Search();
        private void Reset_Click(object sender, RoutedEventArgs e) => _vm.Reset();

        private void Reserve_Click(object sender, RoutedEventArgs e)
        {
            if (TourDisplay.SelectedItem is not TourDTO selectedTour)
            {
                MessageBox.Show("Please select a tour to reserve.");
                return;
            }

            var reservationWindow = new TourReservation(selectedTour);
            //reservationWindow.Owner = this;
            reservationWindow.ShowDialog();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            TouristHome touristHome = new TouristHome(_vm.CurrentUser);
            touristHome.Show();
        }
    }
}
