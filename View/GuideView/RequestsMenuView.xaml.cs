using BookingApp.ViewModels;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class RequestsMenuView : Page
    {
        private readonly RequestsMenuViewModel _vm;
        public RequestsMenuView()
        {
            InitializeComponent();

            _vm = new RequestsMenuViewModel();
            DataContext = _vm;
        }
    }
}
