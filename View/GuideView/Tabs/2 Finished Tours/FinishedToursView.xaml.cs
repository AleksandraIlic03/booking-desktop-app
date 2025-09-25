using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.ViewModels;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class FinishedToursView : Page, IKeyboardShortcuts
    {
        private readonly FinishedToursViewModel _vm;

        public FinishedToursView()
        {
            InitializeComponent();
            _vm = new FinishedToursViewModel();
            DataContext = _vm;

            _vm.ShowMessage += message => System.Windows.MessageBox.Show(message);
            _vm.ShowReviewsRequested += exe => Navigator.Navigate(new TourReviewsView(exe));
            _vm.ShowStatsRequested += exe =>
            {
                var statsWindow = new TouristStatsView(exe);
                statsWindow.Owner = System.Windows.Window.GetWindow(this);
                statsWindow.ShowDialog();
            };

            _vm.ExecutionsChanged += ScrollToTop;

            _vm.FocusListRequested += () =>
            {
                if (ListBoxExecutions.Items.Count > 0)
                {
                    ListBoxExecutions.SelectedIndex = 0;

                    var firstItem = (ListBoxItem)ListBoxExecutions.ItemContainerGenerator.ContainerFromIndex(0);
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

        private void ListBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_vm.SelectedExecution != null)
                Navigator.Navigate(new ExecutionDetailsView(_vm.SelectedExecution));
        }

        private void ListBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter && _vm.SelectedExecution != null)
                Navigator.Navigate(new ExecutionDetailsView(_vm.SelectedExecution));
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _vm.SearchCommand.Execute((sender as TextBox)?.Text);
        }

        private void ScrollToTop()
        {
            if (ListBoxExecutions.Items.Count > 0)
            {
                ListBoxExecutions.ScrollIntoView(ListBoxExecutions.Items[0]);
            }
        }
        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            _vm.ExecuteShortcut(key, modifiers);
        }
    }
}
