using BookingApp.ViewModels;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class ToursMenuView : Page
    {
        private readonly ToursMenuViewModel _vm;

        public ToursMenuView()
        {
            InitializeComponent();

            _vm = new ToursMenuViewModel();
            DataContext = _vm;
        }
    }
}
