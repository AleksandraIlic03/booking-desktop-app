using BookingApp.DTO.GuideDTO;
using BookingApp.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class TouristStatsView : Window
    {
        public TouristStatsView(TourExecutionDTO execution)
        {
            InitializeComponent();
            DataContext = new TouristStatsViewModel(execution);

            this.KeyDown += TouristStatsView_KeyDown;
        }

        private void TouristStatsView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                this.Close();
            }
        }
    }
}
