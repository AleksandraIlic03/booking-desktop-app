using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.ViewModels;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class ScheduledToursView : Page, IKeyboardShortcuts
    {
        private readonly ScheduledToursViewModel _vm;

        public ScheduledToursView()
        {
            InitializeComponent();
            _vm = new ScheduledToursViewModel();
            DataContext = _vm;

            _vm.ShowTourDetailsRequested += Vm_ShowTourDetailsRequested;
            _vm.ShowMessage += Vm_ShowMessage;

            _vm.ExecutionsChanged += ScrollToTop;

            _vm.FocusListRequested += () =>
            {
                if (ScheduledToursListBox.Items.Count > 0)
                {
                    ScheduledToursListBox.SelectedIndex = 0;

                    var firstItem = (ListBoxItem)ScheduledToursListBox.ItemContainerGenerator.ContainerFromIndex(0);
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

        private void Vm_ShowTourDetailsRequested(DTO.GuideDTO.TourDTO tour)
        {
            Navigator.Navigate(new TourDetailsView(tour));
        }

        private void Vm_ShowMessage(string message)
        {
            System.Windows.MessageBox.Show(message);
        }

        private void ListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            _vm.ShowTourDetailsCommand.Execute(null);
        }

        private void ListBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                _vm.ShowTourDetailsCommand.Execute(null);
        }

        private void ScrollToTop()
        {
            if (ScheduledToursListBox.Items.Count > 0)
            {
                ScheduledToursListBox.ScrollIntoView(ScheduledToursListBox.Items[0]);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _vm.FilterCommand.Execute((sender as TextBox)?.Text);
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            _vm.ExecuteShortcut(key, modifiers);
        }
    }
}
