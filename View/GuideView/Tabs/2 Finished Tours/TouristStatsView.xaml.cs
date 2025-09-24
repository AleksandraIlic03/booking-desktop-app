using BookingApp.DTO.GuideDTO;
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
        public TourExecutionDTO Execution { get; set; }
        public TouristStatsView(TourExecutionDTO execution)
        {
            InitializeComponent();
            Execution = execution;
            CalculateStats();
            DataContext = this;
        }

        private void CalculateStats()
        {
            int under18 = 0, between18And50 = 0, over50 = 0;
            foreach (var attendance in Execution.TouristAttendances)
            {
                int age = Convert.ToInt32(attendance.Tourist.Age);

                if (age < 18)
                    under18++;
                else if (age <= 50)
                    between18And50++;
                else
                    over50++;
            }
            Under18Text.Content = $"{under18}";
            Between18And50Text.Content = $"{between18And50}";
            Over50Text.Content = $"{over50}";
        }
    }
}
