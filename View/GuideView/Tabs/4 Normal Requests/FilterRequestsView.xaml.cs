using BookingApp.ViewModels.GuideViewModel;
using System.Windows;

namespace BookingApp.View.GuideView.Tabs._4_Normal_Requests
{
    public partial class FilterRequestsView : Window
    {
        public FilterRequestsViewModel VM { get; }

        public FilterRequestsView()
        {
            InitializeComponent();
            VM = new FilterRequestsViewModel();
            DataContext = VM;

            VM.FilterApplied += vm =>
            {
                this.DialogResult = true;
                this.Close();
            };

            btnSave.Command = VM.SaveCommand;
        }
    }
}
