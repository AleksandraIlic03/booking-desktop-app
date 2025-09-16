using BookingApp.Model;
using BookingApp.ViewModels.GuideViewModel;
using System.Windows.Controls;
using BookingApp.DTO.GuideDTO;

namespace BookingApp.View
{
    public partial class ActiveTourView : Page
    {
        public ActiveTourView(UserDTO user, TourExecutionDTO execution, GuideHomeView parent)
        {
            InitializeComponent();
            DataContext = new ActiveTourViewModel(user, execution, parent);
        }
    }
}
