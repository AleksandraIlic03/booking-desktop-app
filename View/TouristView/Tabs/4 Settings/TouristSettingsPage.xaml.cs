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

namespace BookingApp.View.TouristView.Tabs._4_Settings
{
    /// <summary>
    /// Interaction logic for TouristSettingsPage.xaml
    /// </summary>
    public partial class TouristSettingsPage : Page
    {
        private UserDTO _currentUser;
        public TouristSettingsPage(UserDTO user)
        {
            InitializeComponent();
            _currentUser = user;
        }
    }
}
