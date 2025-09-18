using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.View.TouristView;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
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
using System.Windows.Shapes;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TouristHome.xaml
    /// </summary>
    public partial class TouristHome : Window
    {
        public UserDTO LoggedInUser { get; set; }

        public string WelcomeText => $"Welcome, {LoggedInUser.Username}!";

        public TouristHome(UserDTO user)
        {
            Title = "Home screen";
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
        }

        private void SearchTours_Click(object sender, RoutedEventArgs e)
        {
            TourSearch tourSearch = new TourSearch(LoggedInUser);
            tourSearch.Show();
            Close();
        }

        private void TourReservations_Click(object sender, RoutedEventArgs e)
        {
            MyTourReservations myTourReservations = new MyTourReservations(LoggedInUser);
            myTourReservations.Show();
            Close();
        }

        private void Notifications_Click(object sender, RoutedEventArgs e)
        {
            TouristNotificationWindow notificationWindow = new TouristNotificationWindow();
            notificationWindow.Show();
        }

        private void SpecialRequests_Click(object sender, RoutedEventArgs e)
        {
            SpecialRequestsWindow specialRequestsWindow = new SpecialRequestsWindow(LoggedInUser);
            specialRequestsWindow.Show();
            Close();
        }

        private void LogOut_Click(object sender, RoutedEventArgs e)
        {
            SignInForm signInForm = new SignInForm();
            signInForm.Show();
            Close();
        }
    }
}
