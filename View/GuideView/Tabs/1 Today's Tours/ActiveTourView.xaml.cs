using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.ViewModels.GuideViewModel;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class ActiveTourView : Page
    {
        public ActiveTourView(User user, TourExecution execution, GuideHomeView parent)
        {
            InitializeComponent();
            DataContext = new ActiveTourViewModel(user, execution, parent);
        }
    }
}
