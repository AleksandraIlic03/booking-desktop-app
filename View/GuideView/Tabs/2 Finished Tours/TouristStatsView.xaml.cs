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
    public partial class TouristStatsView : Window
    {
        public TouristStatsView(int under18, int between18And50, int over50)
        {
            InitializeComponent();
            Under18Text.Text = $"Under 18: \t\t{under18}";
            Between18And50Text.Text = $"Between 18 and 50: \t{between18And50}";
            Over50Text.Text = $"Over 50: \t\t\t{over50}";
        }
    }
}
