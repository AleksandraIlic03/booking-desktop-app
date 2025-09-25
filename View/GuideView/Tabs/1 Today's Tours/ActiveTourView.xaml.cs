using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Model;
using BookingApp.Utill;
using BookingApp.ViewModels;
using BookingApp.ViewModels.GuideViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class ActiveTourView : Page, IKeyboardShortcuts
    {
        private readonly ActiveTourViewModel _vm;
        public ActiveTourView(TourExecutionDTO execution)
        {
            InitializeComponent();
            _vm = new ActiveTourViewModel(execution);
            DataContext = _vm;

            _vm.FocusTouristsGridRequested += () =>
            {
                if (_vm.SelectedTourist == null)
                    return;

                TouristGrid.SelectedItem = _vm.SelectedTourist;

                TouristGrid.CurrentCell = new DataGridCellInfo(_vm.SelectedTourist, TouristGrid.Columns[0]);

                TouristGrid.Dispatcher.BeginInvoke(new System.Action(() =>
                {
                    TouristGrid.Focus();
                    Keyboard.Focus(TouristGrid);
                }), System.Windows.Threading.DispatcherPriority.Input);
            };


            _vm.FocusKeyPointsListRequested += () =>
            {
                if (KeyPointsListBox.Items.Count > 0)
                {
                    KeyPointsListBox.SelectedIndex = 0;
                    var firstItem = (ListBoxItem)KeyPointsListBox.ItemContainerGenerator.ContainerFromIndex(0);
                    if (firstItem != null)
                    {
                        firstItem.Focus();
                        Keyboard.Focus(firstItem);
                    }
                }
            };

            KeyPointsListBox.PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    var selectedItem = KeyPointsListBox.SelectedItem as KeyPointCheckboxDTO;
                    if (selectedItem != null && selectedItem.IsEnabled)
                    {
                        selectedItem.IsChecked = !selectedItem.IsChecked;
                    }

                    e.Handled = true;
                }
            };
        }

        private void TouristGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _vm.SelectedTourists = TouristGrid.SelectedItems
                    .OfType<TouristInfoDTO>()
                    .ToList();
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            _vm.ExecuteShortcut(key, modifiers);
        }
    }
}
