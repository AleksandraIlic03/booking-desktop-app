using BookingApp.Repository.GuideRepository;
using BookingApp.ViewModels;
using System.Windows;

namespace BookingApp.View
{
    public partial class ReportDialogView : Window
    {
        public ReportDialogView(TourRepository tourRepository)
        {
            InitializeComponent();
            DataContext = new ReportDialogViewModel(tourRepository);
        }
    }
}
