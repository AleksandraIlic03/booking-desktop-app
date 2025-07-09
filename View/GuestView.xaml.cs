using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace BookingApp.View
{
    public partial class GuestView : UserControl
    {
        private readonly User _guest;

        public GuestView(User guest)
        {
            InitializeComponent();
            _guest = guest;
        }

        private void DispleySearch_Click(object sender, RoutedEventArgs e)
        {
            var accommodationView = new DisplaySearchAccommodation(_guest, Window.GetWindow(this) as WebHostWindow);
            (Window.GetWindow(this) as WebHostWindow).NavigateTo(accommodationView);
        }

        private void Close_Click(object sender, MouseButtonEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

    }
}
