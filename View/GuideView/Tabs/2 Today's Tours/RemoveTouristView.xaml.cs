using BookingApp.DTO.GuideDTO;
using BookingApp.ViewModels;
using System;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class RemoveTouristView : Window
    {
        private readonly RemoveTouristViewModel _vm;
        public RemoveTouristView(TourExecutionDTO execution, KeyPointDTO keyPoint)
        {
            InitializeComponent();

            _vm = new RemoveTouristViewModel(execution, keyPoint);
            DataContext = _vm;

            _vm.RequestClose += () => this.DialogResult = true;
            _vm.RequestClose += Close;

            _vm.OnTouristSelected += tourist =>
            {
                TouristDataGrid.SelectedItem = tourist;
                TouristDataGrid.ScrollIntoView(tourist);
                TouristDataGrid.Dispatcher.BeginInvoke(new Action(() =>
                {
                    TouristDataGrid.Focus();
                    Keyboard.Focus(TouristDataGrid);
                }), System.Windows.Threading.DispatcherPriority.Input);
            };
        }
    }
}
