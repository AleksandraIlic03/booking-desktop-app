using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Utill;
using BookingApp.ViewModels.GuideViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookingApp.View
{
    public partial class ComplexRequestPartView : Page, IKeyboardShortcuts
    {
        private readonly ComplexRequestPartViewModel _vm;
        public ComplexRequestPartView(ObservableCollection<ComplexRequestPartDTO> subRequests)
        {
            InitializeComponent();
            _vm = new ComplexRequestPartViewModel(subRequests);
            DataContext = _vm;

            _vm.FocusListRequested += () =>
            {
                if (ComplexRequestsListBox.Items.Count > 0)
                {
                    ComplexRequestsListBox.SelectedIndex = 0;

                    var firstItem = (ListBoxItem)ComplexRequestsListBox.ItemContainerGenerator.ContainerFromIndex(0);
                    if (firstItem != null)
                    {
                        firstItem.Focus();
                        Keyboard.Focus(firstItem);
                    }
                }
            };
        }
        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            _vm.ExecuteShortcut(key, modifiers);
        }
    }
}
