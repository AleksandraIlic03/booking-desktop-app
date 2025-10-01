using BookingApp.DTO.GuideDTO;
using BookingApp.Utill;
using BookingApp.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class CancelTourView : Window
    {
        private readonly CancelTourViewModel _vm;
        public CancelTourView(TourDTO tour)
        {
            InitializeComponent();
            _vm = new CancelTourViewModel(tour, Close);
            DataContext = _vm;

            _vm.FocusListRequested += () =>
            {
                if (ListBoxStartTimes.Items.Count > 0)
                {
                    ListBoxStartTimes.SelectedIndex = 0;
                    ListBoxStartTimes.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        var firstItem = (ListBoxItem)ListBoxStartTimes.ItemContainerGenerator.ContainerFromIndex(0);
                        firstItem?.Focus();
                        Keyboard.Focus(firstItem);
                    }));
                }
            };

            this.KeyDown += CancelTourView_KeyDown;
        }

        private void CancelTourView_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.I)
            {
                _vm.ExecuteShortcut(Key.I, ModifierKeys.Control);
                e.Handled = true;
            }
            else if (e.Key == Key.Delete)
            {
                _vm.ExecuteShortcut(Key.Delete, ModifierKeys.None);
                e.Handled = true;
            }
        }
    }
}
