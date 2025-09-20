using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.ViewModels.TouristViewModel;
using System.Windows;

namespace BookingApp.View
{
    public partial class TourReservation : Window
    {
        private readonly TourReservationViewModel _vm;

        public TourReservation(TourDTO selected)
        {
            InitializeComponent();
            _vm = new TourReservationViewModel(selected);
            DataContext = _vm;
            Title = $"Reserve tour: {selected.Name}";
        }

        private void AddTourist_Click(object sender, RoutedEventArgs e) => _vm.AddTourist();
        private void RemoveTourist_Click(object sender, RoutedEventArgs e) => _vm.RemoveTourist();

        private void ReserveTour_Click(object sender, RoutedEventArgs e)
        {
            /*bool reserved = _vm.ReserveTour((country, excludedTour) =>
            {
                if (Owner is TourSearch parentWindow && parentWindow.DataContext is TourSearchViewModel vm)
                {
                    vm.SearchAltTours(country, excludedTour);
                    Close();
                }
            });

            if (reserved)*/
                Close();
        }
    }
}
