using BookingApp.Utill;
using BookingApp.ViewModels.GuideViewModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class RequestStatisticsView : Page, IKeyboardShortcuts
    {
        private readonly RequestStatisticsViewModel _vm;

        public RequestStatisticsView()
        {
            InitializeComponent();
            _vm = new RequestStatisticsViewModel();
            DataContext = _vm;
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            _vm.ExecuteShortcut(key, modifiers);
        }
    }
}
