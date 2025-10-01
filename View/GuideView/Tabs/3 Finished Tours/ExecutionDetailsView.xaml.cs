using BookingApp.DTO.GuideDTO;
using BookingApp.ViewModel;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class ExecutionDetailsView : Page
    {
        public ExecutionDetailsView(TourExecutionDTO execution)
        {
            InitializeComponent();
            DataContext = new ExecutionDetailsViewModel(execution);
        }
    }
}
