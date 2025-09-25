using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.ViewModels;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class TodayToursView : Page, IKeyboardShortcuts
    {
        private readonly TodayToursViewModel _vm;

        public TodayToursView()
        {
            InitializeComponent();
            _vm = new TodayToursViewModel();
            DataContext = _vm;

            _vm.StartTourRequested += vm_StartTourRequested;
            _vm.ShowMessage += vm_ShowMessage;

            _vm.ExecutionsChanged += ScrollToTop;

            _vm.FocusListRequested += () =>
            {
                if (TodayToursListBox.Items.Count > 0)
                {
                    TodayToursListBox.SelectedIndex = 0;

                    var firstItem = (ListBoxItem)TodayToursListBox.ItemContainerGenerator.ContainerFromIndex(0);
                    if (firstItem != null)
                    {
                        firstItem.Focus();
                        Keyboard.Focus(firstItem);
                    }
                }
            };
            _vm.FocusFilterRequested += () =>
            {
                FilterTextBox.Focus();
                FilterTextBox.SelectAll();
            };
        }

        private void vm_StartTourRequested(DTO.GuideDTO.TourExecutionDTO tourExecution)
        {
            Navigator.Navigate(new ActiveTourView(tourExecution));
        }

        private void vm_ShowMessage(string message)
        {
            System.Windows.MessageBox.Show(message);
        }

        private void ListBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_vm.SelectedTour != null)
                Navigator.Navigate(new TourDetailsView(_vm.SelectedTour));
        }

        private void ListBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter && _vm.SelectedTour != null)
                Navigator.Navigate(new TourDetailsView(_vm.SelectedTour));
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _vm.FilterCommand.Execute((sender as TextBox)?.Text);
        }

        private void ScrollToTop()
        {
            if (TodayToursListBox.Items.Count > 0)
            {
                TodayToursListBox.ScrollIntoView(TodayToursListBox.Items[0]);
            }
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            _vm.ExecuteShortcut(key, modifiers);
        }
    }
}
