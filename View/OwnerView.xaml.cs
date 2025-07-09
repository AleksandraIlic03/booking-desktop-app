using BookingApp.Model;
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
    /// Interaction logic for OwnerView.xaml
    /// </summary>
    public partial class OwnerView : UserControl
    {

        private readonly User _user;

        public OwnerView(User user)
        {
            InitializeComponent();
            _user = user;

            // Postavi datum
            DateTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy");

            UserNameTextBlock.Text = _user.Username;
            WelcomeTextBlock.Text = $"Dobrodošli, {_user.Username}!";

        }


        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            var accommodationView = new AccommodationView(_user, Window.GetWindow(this) as MobileHostWindow);
            (Window.GetWindow(this) as MobileHostWindow).NavigateTo(accommodationView);

        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
         
        }
    }
}
