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
    public partial class MobileHostWindow : Window
    {
        private User _user;

        public MobileHostWindow(User user)
        {
            InitializeComponent();

            _user = user;
            MainContent.Content = new WizardView(_user, this);
        }

        public void NavigateTo(UserControl nextPage)
        {
            MainContent.Content = nextPage;
        }


    }
}
