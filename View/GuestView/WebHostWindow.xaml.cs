using BookingApp.Model;
using BookingApp.View;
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
using System.Windows.Shapes;

namespace BookingApp.View
{
    public partial class WebHostWindow : Window
    {
        private User _guest;

        public WebHostWindow(User user)
        {
            InitializeComponent();

            _guest = user;

            MainContent.Content = new GuestView(_guest, this);
        }

        public void NavigateTo(UserControl nextPage)
        {
            MainContent.Content = nextPage;
        }

    }
}
